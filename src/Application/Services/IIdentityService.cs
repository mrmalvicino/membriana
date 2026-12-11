using Contracts.Enums;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Application.Services;

/// <summary>
/// Servicio que encapsula las operaciones de <see cref="Microsoft.AspNetCore.Identity"/>
/// relacionadas con la gestión de usuarios y roles.
/// </summary>
public interface IIdentityService
{
    /// <summary>
    /// Obtiene un usuario a partir de su ID.
    /// </summary>
    Task<AppUser?> FindById(string id);

    /// <summary>
    /// Obtiene un usuario a partir de su correo electrónico.
    /// </summary>
    Task<AppUser?> FindByEmail(string email);

    /// <summary>
    /// Valida si la contraseña proporcionada es correcta para un usuario dado.
    /// </summary>
    Task<bool> PasswordIsValid(AppUser user, string password);

    /// <summary>
    /// Crea un nuevo usuario con una contraseña específica.
    /// </summary>
    Task<IdentityResult> CreateUser(AppUser user, string password);

    /// <summary>
    /// Actualiza el email, deja pendiente su confirmación e invalida los enlaces anteriores.
    /// </summary>
    Task<IdentityResult> SetEmail(AppUser user, string email);

    /// <summary>
    /// Actualiza el nombre de usuario mediante las validaciones y normalización de Identity.
    /// </summary>
    Task<IdentityResult> SetUserName(AppUser user, string userName);

    /// <summary>
    /// Le asigna un rol a un usuario.
    /// </summary>
    Task<IdentityResult> AddToRole(AppUser user, AppRole role);

    /// <summary>
    /// Obtiene los roles de un usuario.
    /// </summary>
    Task<IList<string>> GetRoles(AppUser user);

    /// <summary>
    /// Elimina un usuario existente.
    /// </summary>
    Task<IdentityResult> DeleteUser(AppUser user);

    /// <summary>
    /// Genera un token que puede ser enviado por email para verificar su dirección.
    /// </summary>
    Task<string> GenerateEmailConfirmationToken(AppUser user);

    /// <summary>
    /// Valida el Token y persiste EmailConfirmed = true.
    /// </summary>
    Task<IdentityResult> ConfirmEmail(AppUser user, string token);
}
