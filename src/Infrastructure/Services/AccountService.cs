using Application.Repositories;
using Application.Services;
using Domain.Entities;
using Infrastructure.Dtos.Settings;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Infrastructure.Services;

/// <summary>
/// Servicio de aplicación encargado de gestionar el ciclo de vida de las cuentas de usuario.
/// </summary>
public class AccountService : IAccountService
{
    private readonly MembrianaSettingsDto _membrianaSettings;
    private readonly IIdentityService _identityService;
    private readonly IEmailService _emailService;
    private readonly IOrganizationRepository _organizationRepository;

    public AccountService(
        IOptions<MembrianaSettingsDto> membrianaSettings,
        IIdentityService identityService,
        IEmailService emailService,
        IOrganizationRepository organizationRepository
    )
    {
        _membrianaSettings = membrianaSettings.Value;
        _identityService = identityService;
        _emailService = emailService;
        _organizationRepository = organizationRepository;
    }

    /// <summary>
    /// Envía el enlace de confirmación de cuenta sin incluir credenciales.
    /// </summary>
    public async Task SendConfirmationAsync(AppUser user)
    {
        try
        {
            var details = await GetConfirmationDetailsAsync(user);

            await _emailService.SendConfirmationEmailAsync(
                details.UserEmail,
                details.OrganizationName,
                details.ConfirmationLink
            );
        }
        catch (Exception ex)
        {
            throw new ApplicationException(
                "Los cambios se guardaron, pero no se pudo enviar la confirmación "
                    + "al nuevo email. La cuenta sigue sin confirmar. "
                    + "Podés reenviar el enlace desde la pantalla de ingreso.",
                ex
            );
        }
    }

    /// <summary>
    /// Envía la bienvenida y el enlace de confirmación al administrador de una nueva organización.
    /// </summary>
    public async Task SendOrganizationWelcomeAsync(AppUser user)
    {
        var details = await GetConfirmationDetailsAsync(user);

        await _emailService.SendOrganizationWelcomeEmailAsync(
            details.UserEmail,
            details.OrganizationName,
            details.ConfirmationLink
        );
    }

    /// <summary>
    /// Envía la bienvenida, las credenciales y el enlace de confirmación a un usuario
    /// creado desde el backoffice.
    /// </summary>
    public async Task SendUserWelcomeAsync(AppUser user, string temporaryPassword)
    {
        var details = await GetConfirmationDetailsAsync(user);

        await _emailService.SendUserWelcomeEmailAsync(
            details.UserEmail,
            details.OrganizationName,
            details.ConfirmationLink,
            temporaryPassword
        );
    }

    /// <summary>
    /// Sincroniza el email de la persona con su cuenta y deja pendiente su confirmación.
    /// Devuelve true únicamente cuando se modifica el email de la cuenta vinculada.
    /// </summary>
    public async Task<bool> SetEmailAsync(Person person)
    {
        string? email = person.Email?.Trim();

        if (string.IsNullOrWhiteSpace(email) || !new EmailAddressAttribute().IsValid(email))
        {
            throw new ArgumentException("El email no tiene un formato válido.");
        }

        person.Email = email;
        string? userId;
        int organizationId;

        if (person is Member member)
        {
            userId = member.UserId;
            organizationId = member.OrganizationId;
        }
        else if (person is Employee employee)
        {
            userId = employee.UserId;
            organizationId = employee.OrganizationId;
        }
        else
        {
            throw new InvalidOperationException(
                "El tipo de persona no admite una cuenta vinculada."
            );
        }

        if (string.IsNullOrWhiteSpace(userId))
        {
            return false;
        }

        AppUser? user = await _identityService.FindById(userId);

        if (user == null || user.OrganizationId != organizationId)
        {
            throw new KeyNotFoundException("No se encontró la cuenta vinculada a la persona.");
        }

        if (string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        AppUser? existingUser = await _identityService.FindByEmail(email);

        if (existingUser != null && existingUser.Id != user.Id)
        {
            throw new InvalidOperationException("El email ya pertenece a otra cuenta.");
        }

        IdentityResult emailResult = await _identityService.SetEmail(user, email);

        if (!emailResult.Succeeded)
        {
            throw new ArgumentException(
                string.Join(", ", emailResult.Errors.Select(error => error.Description))
            );
        }

        IdentityResult userNameResult = await _identityService.SetUserName(user, email);

        if (!userNameResult.Succeeded)
        {
            throw new ArgumentException(
                string.Join(", ", userNameResult.Errors.Select(error => error.Description))
            );
        }

        return true;
    }

    private async Task<(
        string UserEmail,
        string OrganizationName,
        string ConfirmationLink
    )> GetConfirmationDetailsAsync(AppUser user)
    {
        if (string.IsNullOrWhiteSpace(user.Email))
        {
            throw new InvalidOperationException(
                "El usuario no tiene un correo electrónico válido."
            );
        }

        var token = await _identityService.GenerateEmailConfirmationToken(user);

        var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

        var confirmationLink =
            $"{_membrianaSettings.HostingUrl}/Authentication/ConfirmEmail"
            + $"?userId={user.Id}&token={encodedToken}";

        var organization = await _organizationRepository.GetByIdAsync(user.OrganizationId);

        if (organization == null)
        {
            throw new KeyNotFoundException("La organización del usuario no existe.");
        }

        return (user.Email, organization.Name, confirmationLink);
    }
}
