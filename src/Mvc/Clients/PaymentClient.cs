using AutoMapper;
using Contracts.Dtos.Payment;
using Mvc.Clients.Helpers;
using Mvc.Clients.Interfaces;
using Mvc.ViewModels;

namespace Mvc.Clients;

public class PaymentClient : IPaymentClient
{
	private readonly string _apiBaseUrl;
	private readonly HttpClient _httpClient;
	private readonly IMapper _mapper;

	public PaymentClient(
		IConfiguration configuration,
		HttpClient httpClient,
		IMapper mapper
	)
	{
		_apiBaseUrl = configuration.GetValue<string>("ApiBaseUrl");
		_httpClient = httpClient;
		_mapper = mapper;
	}

	public async Task<List<PaymentViewModel>> GetAllAsync(int organizationId)
	{
		string url = $"{_apiBaseUrl}api/payments?organizationId={organizationId}";
		HttpResponseMessage response = await _httpClient.GetAsync(url);

		await ApiErrorResponseHandler.EnsureSuccessAsync(
			response, "No se pudo obtener la lista de pagos.");

		List<PaymentReadDto> readDtos =
			await response.Content.ReadFromJsonAsync<List<PaymentReadDto>>() ?? new();

		return _mapper.Map<List<PaymentViewModel>>(readDtos);
	}

	public async Task<List<PaymentViewModel>> GetAllByMemberIdAsync(int memberId)
	{
		string url = $"{_apiBaseUrl}api/members/{memberId}/payments";
		HttpResponseMessage response = await _httpClient.GetAsync(url);

		await ApiErrorResponseHandler.EnsureSuccessAsync(
			response, "No se pudo obtener la lista de pagos del miembro.");

		List<PaymentReadDto> readDtos =
			await response.Content.ReadFromJsonAsync<List<PaymentReadDto>>() ?? new();

		return _mapper.Map<List<PaymentViewModel>>(readDtos);
	}

	public async Task<List<PaymentViewModel>> GetAllForLoggedUserAsync()
	{
		string url = $"{_apiBaseUrl}api/members/me/payments";
		HttpResponseMessage response = await _httpClient.GetAsync(url);

		await ApiErrorResponseHandler.EnsureSuccessAsync(
			response, "No se pudo obtener la lista de pagos del usuario actual.");

		List<PaymentReadDto> readDtos =
			await response.Content.ReadFromJsonAsync<List<PaymentReadDto>>() ?? new();

		return _mapper.Map<List<PaymentViewModel>>(readDtos);
	}

	public async Task<PaymentViewModel?> GetByIdForLoggedUserAsync(int id)
	{
		string url = $"{_apiBaseUrl}api/members/me/payments/{id}";
		HttpResponseMessage response = await _httpClient.GetAsync(url);

		if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
		{
			return null;
		}

		await ApiErrorResponseHandler.EnsureSuccessAsync(
			response, "No se pudo obtener el pago del usuario actual.");

		PaymentReadDto? readDto = await response.Content.ReadFromJsonAsync<PaymentReadDto>();

		if (readDto == null)
		{
			throw new InvalidOperationException(
				"La API devolvió una respuesta vacía al obtener el pago del usuario actual.");
		}

		return _mapper.Map<PaymentViewModel>(readDto);
	}

	public async Task<PaymentViewModel?> GetByIdAsync(int id)
	{
		string url = $"{_apiBaseUrl}api/payments/{id}";
		HttpResponseMessage response = await _httpClient.GetAsync(url);

		if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
		{
			return null;
		}

		await ApiErrorResponseHandler.EnsureSuccessAsync(response, "No se pudo obtener el pago.");

		PaymentReadDto? readDto = await response.Content.ReadFromJsonAsync<PaymentReadDto>();

		if (readDto == null)
		{
			throw new InvalidOperationException(
				"La API devolvió una respuesta vacía al obtener el pago.");
		}

		return _mapper.Map<PaymentViewModel>(readDto);
	}

	public async Task<PaymentViewModel?> CreateAsync(PaymentViewModel viewModel)
	{
		PaymentCreateDto createDto = _mapper.Map<PaymentCreateDto>(viewModel);
		string url = $"{_apiBaseUrl}api/payments";
		HttpResponseMessage response = await _httpClient.PostAsJsonAsync(url, createDto);

		await ApiErrorResponseHandler.EnsureSuccessAsync(response, "No se pudo registrar el pago.");

		PaymentReadDto? readDto = await response.Content.ReadFromJsonAsync<PaymentReadDto>();

		if (readDto == null)
		{
			throw new InvalidOperationException(
				"La API devolvió una respuesta vacía al registrar el pago.");
		}

		return _mapper.Map<PaymentViewModel>(readDto);
	}

	public async Task<PaymentViewModel?> UpdateAsync(PaymentViewModel viewModel)
	{
		PaymentUpdateDto updateDto = _mapper.Map<PaymentUpdateDto>(viewModel);
		string url = $"{_apiBaseUrl}api/payments/{viewModel.Id}";
		HttpResponseMessage response = await _httpClient.PutAsJsonAsync(url, updateDto);

		await ApiErrorResponseHandler.EnsureSuccessAsync(
			response, "No se pudo actualizar el pago.");

		PaymentReadDto? readDto = await response.Content.ReadFromJsonAsync<PaymentReadDto>();

		if (readDto == null)
		{
			throw new InvalidOperationException(
				"La API devolvió una respuesta vacía al actualizar el pago.");
		}

		return _mapper.Map<PaymentViewModel>(readDto);
	}

	public async Task DeleteAsync(int id)
	{
		string url = $"{_apiBaseUrl}api/payments/{id}";
		HttpResponseMessage response = await _httpClient.DeleteAsync(url);
		await ApiErrorResponseHandler.EnsureSuccessAsync(response, "No se pudo eliminar el pago.");
	}

	public async Task<decimal> GetMonthlyIncomeAsync(int organizationId, int year, int month)
	{
		string url = $"{_apiBaseUrl}api/payments/get-monthly-income" +
			$"?organizationId={organizationId}&year={year}&month={month}";

		HttpResponseMessage response = await _httpClient.GetAsync(url);

		await ApiErrorResponseHandler.EnsureSuccessAsync(
			response, "No se pudo obtener el ingreso mensual.");

		MonthlyIncomeResponseDto? dto =
			await response.Content.ReadFromJsonAsync<MonthlyIncomeResponseDto>();

		if (dto is null)
		{
			throw new InvalidOperationException($"Respuesta vacía de {url}");
		}

		return dto.Amount;
	}
}
