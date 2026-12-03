using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Mvc.Authentication;
using Mvc.Clients;
using Mvc.Clients.Interfaces;
using System.Globalization;
using System.Security.Claims;
using System.Text;

namespace Mvc;

/// <summary>
/// Punto de entrada de la aplicación y bootstrapper del frontend MVC.
/// Configura el contenedor de dependencias (DI), middleware pipeline y rutas.
/// </summary>
public class Program
{
    /// <summary>
    /// Método principal que inicializa y ejecuta la aplicación web.
    /// </summary>
    /// <param name="args">Argumentos de línea de comandos.</param>
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var jwtSettings = builder.Configuration.GetSection("Jwt");
        var signingKey = jwtSettings["Key"];

        if (string.IsNullOrWhiteSpace(signingKey) || Encoding.UTF8.GetByteCount(signingKey) < 32)
        {
            throw new InvalidOperationException("Configure Jwt:Key con una clave de al menos 32 bytes mediante un proveedor de secretos.");
        }

        if (string.IsNullOrWhiteSpace(jwtSettings["Issuer"]) || string.IsNullOrWhiteSpace(jwtSettings["Audience"]))
        {
            throw new InvalidOperationException("Configure Jwt:Issuer y Jwt:Audience con los mismos valores que la API.");
        }

        if (jwtSettings.GetValue<int>("ExpireMinutes") <= 0)
        {
            throw new InvalidOperationException("Jwt:ExpireMinutes debe ser mayor que cero.");
        }

        var key = Encoding.UTF8.GetBytes(signingKey);

        builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

        #region Authentication

        builder.Services.AddHttpContextAccessor();
        builder.Services.AddHttpClient<IAuthenticationClient, AuthenticationClient>();
        builder.Services.AddScoped<ICookieService, CookieService>();

        builder.Services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = true;
                options.SaveToken = true;
                options.MapInboundClaims = true;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtSettings["Issuer"],
                    ValidateAudience = true,
                    ValidAudience = jwtSettings["Audience"],
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,
                    RoleClaimType = ClaimTypes.Role
                };

                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        context.Token = context.Request.Cookies["jwt"];

                        if (string.IsNullOrWhiteSpace(context.Token))
                        {
                            context.NoResult();
                        }

                        return Task.CompletedTask;
                    },
                    OnTokenValidated = context =>
                    {
                        var cookieService = context.HttpContext.RequestServices.GetRequiredService<ICookieService>();

                        cookieService.SetJwtCookie(
                            context.Request.Cookies["jwt"]!,
                            new DateTimeOffset(context.SecurityToken.ValidTo, TimeSpan.Zero));

                        return Task.CompletedTask;
                    },
                    OnAuthenticationFailed = context =>
                    {
                        context.HttpContext.RequestServices.GetRequiredService<ICookieService>().DeleteJwtCookie();
                        return Task.CompletedTask;
                    },
                    OnChallenge = context =>
                    {
                        context.HandleResponse();
                        context.HttpContext.RequestServices.GetRequiredService<ICookieService>().DeleteJwtCookie();
                        var returnUrl = context.Request.PathBase + context.Request.Path + context.Request.QueryString;
                        var loginUrl = context.Request.PathBase + "/Authentication/Login";
                        context.Response.Redirect(loginUrl + "?returnUrl=" + Uri.EscapeDataString(returnUrl));
                        return Task.CompletedTask;
                    }
                };
            });

        builder.Services.AddAuthorization(AuthorizationPolicies.Configure);

        #endregion

        #region HTTP Client

        builder.Services.AddTransient<JwtCookieHandler>();

        builder.Services.AddHttpClient<IEmployeeClient, EmployeeClient>()
            .AddHttpMessageHandler<JwtCookieHandler>();

        builder.Services.AddHttpClient<IMemberClient, MemberClient>()
            .AddHttpMessageHandler<JwtCookieHandler>();

        builder.Services.AddHttpClient<IMembershipPlanClient, MembershipPlanClient>()
            .AddHttpMessageHandler<JwtCookieHandler>();

        builder.Services.AddHttpClient<IPaymentClient, PaymentClient>()
            .AddHttpMessageHandler<JwtCookieHandler>();

        builder.Services.AddHttpClient<IMemberStatusClient, MemberStatusClient>()
            .AddHttpMessageHandler<JwtCookieHandler>();

        builder.Services.AddHttpClient<IUserClient, UserClient>()
            .AddHttpMessageHandler<JwtCookieHandler>();

        #endregion

        #region MVC

        builder.Services.AddControllersWithViews();
        builder.Services.AddSession();

        #endregion

        var app = builder.Build();

        #region Middleware Pipeline

        if (app.Environment.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
            app.UseStatusCodePagesWithReExecute("/Error/{0}");
        }
        else
        {
            app.UseExceptionHandler("/Error");
            app.UseStatusCodePagesWithReExecute("/Error/{0}");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseSession();
        app.UseAuthentication();
        app.UseMiddleware<ApiAuthorizationMiddleware>();
        app.UseAuthorization();

        app.MapAreaControllerRoute(
            name: "admin",
            areaName: "Admin",
            pattern: "Admin/{controller=Dashboard}/{action=Index}/{id?}"
        );

        app.MapAreaControllerRoute(
            name: "portal",
            areaName: "Portal",
            pattern: "Portal/{controller=Dashboard}/{action=Index}/{id?}"
        );

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}"
        );

        #endregion

        #region Globalization

        var culture = new CultureInfo("es-AR");

        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;

        #endregion

        app.Run();
    }
}
