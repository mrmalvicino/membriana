using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Mvc.ViewModels;
using System.Diagnostics;

namespace Mvc.Controllers;

/// <summary>
/// Controlador para manejar mostrar errores.
/// </summary>
public class ErrorController : Controller
{
	/// <summary>
	/// Maneja las excepciones disparadas desde el Middleware Pipeline
	/// por <c>UseExceptionHandler</c>.
	/// </summary>
	[Route("Error")]
	public IActionResult Index()
	{
		IExceptionHandlerPathFeature? feature =
			HttpContext.Features.Get<IExceptionHandlerPathFeature>();

		ErrorViewModel errorViewModel = new ErrorViewModel
		{
			RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
			Path = feature?.Path,
			StatusCode = StatusCodes.Status500InternalServerError,
		};

		Response.StatusCode = StatusCodes.Status500InternalServerError;

		return View("Error", errorViewModel);
	}

	/// <summary>
	/// Maneja los códigos de estado disparados desde el Middleware Pipeline
	/// por <c>UseStatusCodePagesWithReExecute</c>.
	/// </summary>
	[Route("Error/{statusCode:int}")]
	public IActionResult StatusCode(int statusCode)
	{
		ErrorViewModel errorViewModel = new ErrorViewModel
		{
			RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
			StatusCode = statusCode
		};

		switch (statusCode)
		{
			case StatusCodes.Status404NotFound:
				return View("NotFound", errorViewModel);
			case StatusCodes.Status403Forbidden:
				return View("Forbidden", errorViewModel);
			default:
				return View("StatusCode", errorViewModel);
		}
	}
}
