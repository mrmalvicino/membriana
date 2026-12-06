using Contracts.Interfaces;

namespace Application.Repositories;

/// <summary>
/// Repositorio genérico que define consultas a la base de datos para operaciones CRUD.
/// </summary>
public interface IBaseRepository<T> where T : class, IIdentifiable
{
    /// <summary>
    /// Obtiene todas las entidades de todas las organizaciones.
    /// </summary>
    Task<IEnumerable<T>> GetAllAsync();

    /// <summary>
    /// Obtiene todas las entidades de una organización.
    /// </summary>
    Task<IEnumerable<T>> GetAllAsync(int organizationId);

    /// <summary>
    /// Obtiene una entidad de una organización.
    /// </summary>
    Task<T?> GetByIdAsync(int id);

    /// <summary>
    /// Prepara el alta y devuelve la entidad trackeada, sin recargarla ni persistirla.
    /// Los identificadores autogenerados se obtienen al guardar la unidad de trabajo.
    /// </summary>
    Task<T> AddAsync(T entity);

    /// <summary>
    /// Prepara la modificación y devuelve la entidad trackeada, sin persistirla.
    /// </summary>
    Task<T> UpdateAsync(T entity);

    /// <summary>
    /// Prepara la eliminación de una entidad, sin persistirla.
    /// </summary>
    Task<bool> DeleteAsync(int id);
}
