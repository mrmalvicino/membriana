using Contracts.Dtos.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mvc.Clients.Interfaces;
using Mvc.ViewModels;
using Mvc.Authentication;
using Mvc.Exceptions;

namespace Mvc.Controllers;

[Authorize(Policy = AuthorizationPolicies.AuthenticatedUser)]
public class ProfileController : Controller
{
    private readonly IUserClient _userClient;

    public ProfileController(IUserClient userClient)
    {
        _userClient = userClient;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        try
        {
            UserProfileReadDto profile = await _userClient.GetUserProfileAsync();

            var profileViewModel = new ProfileViewModel
            {
                Name = profile.Name,
                UserEmail = profile.Email,
                Phone = profile.Phone,
                BirthDate = profile.BirthDate,
                Dni = profile.Dni,
                ProfileImageUrl = profile.ProfileImageUrl,
                HasAssociatedPerson = profile.HasAssociatedPerson
            };

            return View(profileViewModel);
        }
        catch (Exception ex) when (ex is not ApiAuthorizationException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(new ProfileViewModel { LoadFailed = true });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProfileViewModel profileViewModel)
    {
        try
        {
            var loggedUserContext = await _userClient.GetLoggedUserContextAsync();
            profileViewModel.HasAssociatedPerson =
                loggedUserContext.MemberId.HasValue || loggedUserContext.EmployeeId.HasValue;
        }
        catch (Exception ex) when (ex is not ApiAuthorizationException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }

        if (!ModelState.IsValid)
        {
            return View(nameof(Index), profileViewModel);
        }

        try
        {
            var updatedProfile = await _userClient.UpdateUserProfileAsync(
                new UserProfileUpdateDto
                {
                    Name = profileViewModel.Name,
                    UserEmail = profileViewModel.UserEmail,
                    Phone = profileViewModel.Phone,
                    BirthDate = profileViewModel.BirthDate,
                    Dni = profileViewModel.Dni,
                    ProfileImageUrl = profileViewModel.ProfileImageUrl
                }
            );

            TempData["ProfileSuccess"] = "Tus datos se actualizaron correctamente.";

            if (!updatedProfile.EmailConfirmed)
            {
                TempData["ProfileSuccess"] =
                    "Tus datos se actualizaron. El email está pendiente de confirmación. "
                    + "Revisá tu correo y confirmá la dirección antes de volver a iniciar sesión.";
            }

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex) when (ex is not ApiAuthorizationException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(nameof(Index), profileViewModel);
        }
    }
}
