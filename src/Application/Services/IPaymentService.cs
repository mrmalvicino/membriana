using Domain.Entities;

namespace Application.Services;

/// <summary>
/// Consulta pagos y totales de ingresos para los escenarios de aplicación.
/// </summary>
public interface IPaymentService
{
	/// <summary>
	/// Obtiene un pago por su identificador, o nulo cuando no existe.
	/// </summary>
	Task<Payment?> GetByIdAsync(int paymentId);

	/// <summary>
	/// Obtiene los ingresos de la organización para el año y mes indicados.
	/// </summary>
	Task<decimal> GetMonthlyIncomeAsync(int organizationId, int year, int month);

	/// <summary>
	/// Obtiene los pagos asociados al socio indicado.
	/// </summary>
	Task<List<Payment>> GetAllByMemberIdAsync(int memberId);
}
