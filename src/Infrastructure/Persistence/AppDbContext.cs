using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Infrastructure.Persistence;

/// <summary>
/// Representa el contexto de la base de datos para la aplicación.
/// Hereda de IdentityDbContext para incluir la funcionalidad de autenticación y
/// autorización proporcionada por ASP.NET Core Identity.
/// Define las entidades y relaciones del modelo de datos, así como la configuración
/// de la base de datos.
/// </summary>
public class AppDbContext : IdentityDbContext<AppUser>
{
    /// <summary>
    /// Constructor principal.
    /// </summary>
    public AppDbContext(DbContextOptions<AppDbContext> options)
    : base(options)
    {

    }

    public DbSet<Employee> Employees { get; set; }
    public DbSet<Image> Images { get; set; }
    public DbSet<Member> Members { get; set; }
    public DbSet<MembershipPlan> MembershipPlans { get; set; }
    public DbSet<MemberStatusEvent> MemberStatusEvents { get; set; }
    public DbSet<Organization> Organizations { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<Person> People { get; set; }
    public DbSet<PricingPlan> PricingPlans { get; set; }

    /// <summary>
    /// Establece opciones adicionales, como la conexión a la base de datos y el proveedor
    /// de base de datos.
    /// </summary>
    /// <remarks>
    /// En este caso, se ignora la advertencia de cambios pendientes en el modelo, ya que
    /// se están utilizando datos de ejemplo (dummy data) y no se requiere una migración
    /// completa del modelo.
    /// </remarks>
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning)); // Dummy data
    }

    /// <summary>
    /// Método que se llama al crear el modelo de datos. Configura las entidades, relaciones,
    /// restricciones y tipos de datos específicos para la base de datos.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        SeedStableData(builder);
    }

    /// <summary>
    /// Inicializa datos estables en la base de datos que son necesarios para el funcionamiento
    /// de la aplicación. Estos datos no deben eliminarse y permanecen en todas las migraciones.
    /// </summary>
    private static void SeedStableData(ModelBuilder builder)
    {
        builder.Entity<PricingPlan>().HasData(
            new PricingPlan
            {
                Id = (int)Domain.Enums.PricingPlan.Free,
                Name = "Plan gratuito",
                Amount = 0
            },
            new PricingPlan
            {
                Id = (int)Domain.Enums.PricingPlan.Professional,
                Name = "Plan profesional",
                Amount = 20
            },
            new PricingPlan
            {
                Id = (int)Domain.Enums.PricingPlan.Enterprise,
                Name = "Plan empresarial",
                Amount = 30
            }
        );

        builder.Entity<IdentityRole>().HasData(
            new IdentityRole
            {
                Id = ((int)Contracts.Enums.AppRole.Admin).ToString(),
                Name = Contracts.Enums.AppRole.Admin.ToString(),
                NormalizedName = Contracts.Enums.AppRole.Admin.ToString().ToUpper()
            },
            new IdentityRole
            {
                Id = ((int)Contracts.Enums.AppRole.Employee).ToString(),
                Name = Contracts.Enums.AppRole.Employee.ToString(),
                NormalizedName = Contracts.Enums.AppRole.Employee.ToString().ToUpper()
            },
            new IdentityRole
            {
                Id = ((int)Contracts.Enums.AppRole.Member).ToString(),
                Name = Contracts.Enums.AppRole.Member.ToString(),
                NormalizedName = Contracts.Enums.AppRole.Member.ToString().ToUpper()
            }
        );
    }
}
