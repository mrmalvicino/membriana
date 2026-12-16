using Application.Repositories;
using Domain.Entities;
using Infrastructure.Persistence;

namespace Infrastructure.Repositories;

/// <summary>
/// Prepara cambios de imágenes en el contexto de persistencia compartido.
/// </summary>
public class ImageRepository : IImageRepository
{
	private readonly AppDbContext _dbContext;

	public ImageRepository(AppDbContext dbContext)
	{
		_dbContext = dbContext;
	}

	/// <inheritdoc />
	public void Add(Image image)
	{
		_dbContext.Images.Add(image);
	}

	/// <inheritdoc />
	public void Delete(Image image)
	{
		_dbContext.Images.Remove(image);
	}
}
