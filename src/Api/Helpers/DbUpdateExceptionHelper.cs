using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Api.Helpers;

/// <summary>
/// Traduce conflictos de concurrencia e integridad de SQL Server a mensajes de la API.
/// </summary>
internal static class DbUpdateExceptionHelper
{
	/// <summary>
	/// Reconoce conflictos de persistencia sin exponer detalles SQL.
	/// </summary>
	/// <param name="exception">Error de persistencia recibido de Entity Framework.</param>
	/// <param name="message">Mensaje del conflicto, o una cadena vacía si no se reconoce.</param>
	/// <returns>Indica si el error corresponde a un conflicto conocido.</returns>
	public static bool TryCreateConflictMessage(DbUpdateException exception, out string message)
	{
		if (exception is DbUpdateConcurrencyException)
		{
			message = "El recurso fue modificado o eliminado por otra operación.";
			return true;
		}

		if (exception.InnerException is SqlException sqlException && sqlException.Number == 547)
		{
			message =
				"La operación no puede completarse porque existen recursos relacionados " +
				"o referencias inválidas.";

			return true;
		}

		if (!IsUniqueConstraintViolation(exception, out string? sqlMessage))
		{
			message = string.Empty;
			return false;
		}

		if (sqlMessage.Contains(
			"IX_MembershipPlans_OrganizationId_Name", StringComparison.OrdinalIgnoreCase))
		{
			message = "Ya existe un plan de membresía con ese nombre.";
			return true;
		}

		if (sqlMessage.Contains(
			"IX_Employees_OrganizationId_UserId", StringComparison.OrdinalIgnoreCase))
		{
			message = "Ya existe un empleado asociado a ese usuario en la organización.";
			return true;
		}

		message = "Ya existe un recurso con esos datos.";
		return true;
	}

	/// <summary>
	/// Identifica los códigos de SQL Server correspondientes a claves únicas duplicadas.
	/// </summary>
	private static bool IsUniqueConstraintViolation(
		DbUpdateException exception, out string sqlMessage)
	{
		if (exception.InnerException is SqlException sqlException)
		{
			sqlMessage = sqlException.Message;
			return sqlException.Number is 2601 or 2627;
		}

		sqlMessage = string.Empty;
		return false;
	}
}
