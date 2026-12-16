using Domain.Entities;

namespace Application.Repositories;

/// <summary>
/// Prepara altas y bajas de imágenes sin persistirlas.
/// El caso de uso confirma los cambios mediante IUnitOfWork.SaveChangesAsync.
/// </summary>
public interface IImageRepository
{
	/// <summary>
	/// Prepara una imagen para su creación.
	/// </summary>
	void Add(Image image);

	/// <summary>
	/// Prepara la eliminación de una imagen, aunque todavía no tenga un ID definitivo.
	/// </summary>
	void Delete(Image image);
}
