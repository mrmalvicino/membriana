using Domain.Entities;

namespace Application.Services;

/// <summary>
/// Servicio de aplicación encargado de gestionar el ciclo de vida de las cuentas de usuario.
/// </summary>
public interface IAccountService
{
    /// <summary>
    /// Reenvía el enlace de confirmación de cuenta sin incluir credenciales.
    /// </summary>
    Task SendConfirmationAsync(AppUser user);

    /// <summary>
    /// Envía la bienvenida y el enlace de confirmación al administrador de una nueva organización.
    /// </summary>
    Task SendOrganizationWelcomeAsync(AppUser user);

    /// <summary>
    /// Envía la bienvenida, las credenciales y el enlace de confirmación a un usuario
    /// creado desde el backoffice.
    /// </summary>
    Task SendUserWelcomeAsync(AppUser user, string temporaryPassword);

    /// <summary>
    /// Prepara el cambio de email de la cuenta vinculada sin persistirlo.
    /// Devuelve true si cambió el email, o false si no cambió
    /// o la persona no tiene una cuenta vinculada.
    /// </summary>
    Task<bool> SetEmailAsync(Person person);
}
