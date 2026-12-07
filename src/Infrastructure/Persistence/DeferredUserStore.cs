using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

/// <summary>
/// Mantiene los cambios de Identity pendientes hasta guardar la unidad de trabajo.
/// </summary>
/// <remarks>
/// Es necesario para que <see cref="UserManager{TUser}"/> no invoque internamente
/// <see cref="DbContext.SaveChanges()"/> de manera automática. No tiene invocaciones porque su
/// funcionamiento está dado por inyección de dependencias.
/// </remarks>
public class DeferredUserStore : UserStore<AppUser, IdentityRole, AppDbContext>
{
    public DeferredUserStore(AppDbContext context, IdentityErrorDescriber? describer = null)
        : base(context, describer)
    {
        AutoSaveChanges = false;
    }

    public override Task<IdentityResult> UpdateAsync(AppUser user, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (Context.Entry(user).State == EntityState.Added)
        {
            user.ConcurrencyStamp = Guid.NewGuid().ToString();
            return Task.FromResult(IdentityResult.Success);
        }

        return base.UpdateAsync(user, cancellationToken);
    }
}
