using Application.Repositories;
using Application.Services;
using Domain.Entities;

namespace Infrastructure.Services;

/// <summary>
/// Delega las consultas de pagos y de ingresos en el repositorio de pagos.
/// </summary>
public class PaymentService : IPaymentService
{
	private readonly IPaymentRepository _paymentRepository;

	public PaymentService(IPaymentRepository paymentRepository)
	{
		_paymentRepository = paymentRepository;
	}

	/// <inheritdoc />
	public async Task<Payment?> GetByIdAsync(int paymentId)
	{
		return await _paymentRepository.GetByIdAsync(paymentId);
	}

	/// <inheritdoc />
	public async Task<decimal> GetMonthlyIncomeAsync(int organizationId, int year, int month)
	{
		return await _paymentRepository.GetMonthlyIncomeAsync(organizationId, year, month);
	}

	/// <inheritdoc />
	public async Task<List<Payment>> GetAllByMemberIdAsync(int memberId)
	{
		return await _paymentRepository.GetAllByMemberIdAsync(memberId);
	}
}
