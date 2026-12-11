using Application.Repositories;
using Application.Services;
using Domain.Entities;
using Infrastructure.Dtos.Settings;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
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
    /// Reenvía el enlace de confirmación de cuenta sin incluir credenciales.
    /// </summary>
    public async Task SendConfirmationAsync(AppUser user)
    {
        var details = await GetConfirmationDetailsAsync(user);

        await _emailService.SendConfirmationEmailAsync(
            details.UserEmail,
            details.OrganizationName,
            details.ConfirmationLink
        );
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
