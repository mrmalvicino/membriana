using Contracts.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Mvc.Authentication;
using Mvc.Clients.Interfaces;
using Mvc.Exceptions;
using Mvc.ViewModels;

namespace Mvc.Controllers;

public class AuthenticationController : Controller
{
    private readonly IAuthenticationClient _authenticationClient;
    private readonly ICookieService _cookieService;

    public AuthenticationController(
        IAuthenticationClient authenticationClient,
        ICookieService cookieService
    )
    {
        _authenticationClient = authenticationClient;
        _cookieService = cookieService;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = Url.IsLocalUrl(returnUrl) ? returnUrl : null;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel loginViewModel, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = Url.IsLocalUrl(returnUrl) ? returnUrl : null;

        if (!ModelState.IsValid)
        {
            return View(loginViewModel);
        }

        try
        {
            var loginResponse = await _authenticationClient.LoginAsync(loginViewModel);

            if (loginResponse is null || string.IsNullOrWhiteSpace(loginResponse.Token))
            {
                ModelState.AddModelError("", "No se recibió una respuesta válida.");
                return View(loginViewModel);
            }

            _cookieService.SetJwtCookie(loginResponse.Token);

            return RedirectToAction(
                nameof(RedirectAfterLogin),
                new { returnUrl = ViewData["ReturnUrl"] }
            );
        }
        catch (BusinessRuleException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(loginViewModel);
        }
        catch (ApplicationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(loginViewModel);
        }
    }

    [HttpGet]
    [Authorize(Policy = AuthorizationPolicies.AuthenticatedUser)]
    public IActionResult RedirectAfterLogin(string? returnUrl = null)
    {
        if (Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl!);
        }

        if (User.IsInRole(AppRole.Member.ToString()))
        {
            return RedirectToAction("Index", "Dashboard", new { area = "Portal" });
        }

        if (User.IsInRole(AppRole.Admin.ToString()) || User.IsInRole(AppRole.Employee.ToString()))
        {
            return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
        }

        return Forbid();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        _cookieService.DeleteJwtCookie();
        return RedirectToAction("Login", "Authentication");
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel registerViewModel)
    {
        if (!ModelState.IsValid)
        {
            return View(registerViewModel);
        }

        try
        {
            var registerResponseDto = await _authenticationClient.RegisterAsync(registerViewModel);

            if (registerResponseDto is null)
            {
                ModelState.AddModelError("", "No se recibió una respuesta válida.");
                return View(registerViewModel);
            }

            TempData["EmailSendTo"] = registerResponseDto.UserEmail;
            TempData["EmailSendIsSuccess"] = true;
            TempData["EmailSendMessage"] = registerResponseDto.Message;

            return RedirectToAction(nameof(RegisterConfirmation));
        }
        catch (BusinessRuleException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(registerViewModel);
        }
        catch (ApplicationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(registerViewModel);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResendConfirmation(
        ResendConfirmationViewModel resendConfirmationViewModel
    )
    {
        TempData["EmailSendTo"] = resendConfirmationViewModel.Email;

        try
        {
            var response = await _authenticationClient.ResendConfirmationAsync(resendConfirmationViewModel);

            TempData["EmailSendIsSuccess"] = true;
            TempData["EmailSendMessage"] = response?.Message ?? "Te reenviamos el correo de confirmación.";
        }
        catch (Exception ex)
        {
            TempData["EmailSendIsSuccess"] = false;
            TempData["EmailSendMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(RegisterConfirmation));
    }

    [HttpGet]
    public IActionResult RegisterConfirmation()
    {
        var registerConfirmation = new RegisterConfirmationViewModel
        {
            Email = TempData["EmailSendTo"] as string ?? string.Empty,
            IsSuccess = TempData["EmailSendIsSuccess"] as bool? ?? false,
            Message = TempData["EmailSendMessage"] as string ?? string.Empty
        };

        TempData.Keep("EmailSendTo");
        TempData.Keep("EmailSendIsSuccess");
        TempData.Keep("EmailSendMessage");

        return View(registerConfirmation);
    }

    [HttpGet]
    public async Task<IActionResult> ConfirmEmail([FromQuery] string userId, [FromQuery] string token)
    {
        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(token))
        {
            return View(
                new ResponseViewModel
                {
                    IsSuccess = false,
                    Message = "El enlace de confirmación es inválido o está incompleto."
                }
            );
        }

        try
        {
            var response = await _authenticationClient.ConfirmEmailAsync(
                new ConfirmEmailViewModel
                {
                    UserId = userId,
                    Token = token
                }
            );

            return View(
                new ResponseViewModel
                {
                    IsSuccess = true,
                    Message = response.Message
                }
            );
        }
        catch (Exception ex)
        {
            return View(
                new ResponseViewModel
                {
                    IsSuccess = false,
                    Message = ex.Message
                }
            );
        }
    }
}
