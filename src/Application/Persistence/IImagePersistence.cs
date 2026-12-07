using Domain.Entities;

namespace Application.Persistence;

/// <summary>
/// Prepara cambios de imágenes en el mismo contexto que los repositorios.
/// El caso de uso debe confirmarlos explícitamente mediante IUnitOfWork.SaveChangesAsync.
/// No depende de escrituras ni guardados realizados por otros repositorios.
/// </summary>
public interface IImagePersistence
{
    /// <summary>
    /// Prepara una imagen para su creación.
    /// </summary>
    void StageCreation(Image image);

    /// <summary>
    /// Prepara una imagen para su eliminación.
    /// </summary>
    void StageDeletion(Image image);
}
