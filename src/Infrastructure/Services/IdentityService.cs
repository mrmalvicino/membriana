using Application.Services;
using Contracts.Enums;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Services;

/// <summary>
/// Servicio que encapsula las operaciones de <see cref="Microsoft.AspNetCore.Identity"/>
/// relacionadas con la gestión de usuarios y roles.
/// </summary>
public class IdentityService : IIdentityService
{
    private readonly UserManager<AppUser> _userManager;

    /// <summary>
    /// Constructor principal.
    /// </summary>
    public IdentityService(UserManager<AppUser> userManager)
    {
        _userManager = userManager;
    }

    /// <summary>
    /// Obtiene un usuario a partir de su ID.
    /// </summary>
    public async Task<AppUser?> FindById(string id)
    {
        return await _userManager.FindByIdAsync(id);
    }

    /// <summary>
    /// Obtiene un usuario a partir de su correo electrónico.
    /// </summary>
    public async Task<AppUser?> FindByEmail(string email)
    {
        return await _userManager.FindByEmailAsync(email);
    }

    /// <summary>
    /// Valida si la contraseña proporcionada es correcta para un usuario dado.
    /// </summary>
    public async Task<bool> PasswordIsValid(AppUser user, string password)
    {
        return await _userManager.CheckPasswordAsync(user, password);
    }

    /// <summary>
    /// Crea un nuevo usuario con una contraseña específica.
    /// </summary>
    public async Task<IdentityResult> CreateUser(AppUser user, string password)
    {
        return await _userManager.CreateAsync(user, password);
    }

    /// <summary>
    /// Actualiza el email, deja pendiente su confirmación e invalida los enlaces anteriores.
    /// </summary>
    public async Task<IdentityResult> SetEmail(AppUser user, string email)
    {
        return await _userManager.SetEmailAsync(user, email);
    }

    /// <summary>
    /// Actualiza el nombre de usuario mediante las validaciones y normalización de Identity.
    /// </summary>
    public async Task<IdentityResult> SetUserName(AppUser user, string userName)
    {
        return await _userManager.SetUserNameAsync(user, userName);
    }

    /// <summary>
    /// Le asigna un rol a un usuario.
    /// </summary>
    public async Task<IdentityResult> AddToRole(AppUser user, AppRole role)
    {
        return await _userManager.AddToRoleAsync(user, role.ToString());
    }

    /// <summary>
    /// Obtiene los roles de un usuario.
    /// </summary>
    public async Task<IList<string>> GetRoles(AppUser user)
    {
        return await _userManager.GetRolesAsync(user);
    }

    /// <summary>
    /// Elimina un usuario existente.
    /// </summary>
    public async Task<IdentityResult> DeleteUser(AppUser user)
    {
        return await _userManager.DeleteAsync(user);
    }

    /// <summary>
    /// Genera un token que puede ser enviado por email para verificar su dirección.
    /// </summary>
    public async Task<string> GenerateEmailConfirmationToken(AppUser user)
    {
        return await _userManager.GenerateEmailConfirmationTokenAsync(user);
    }

    /// <summary>
    /// Valida el token y asigna EmailConfirmed = true.
    /// </summary>
    public async Task<IdentityResult> ConfirmEmail(AppUser user, string token)
    {
        return await _userManager.ConfirmEmailAsync(user, token);
    }
}
