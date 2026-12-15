using Contracts.Dtos.MemberStatus;
using Contracts.Enums;
using Mvc.Clients.Helpers;
using Mvc.Clients.Interfaces;

namespace Mvc.Clients;

public class MemberStatusClient : IMemberStatusClient
{
	private readonly string _apiBaseUrl;
	private readonly HttpClient _httpClient;

	public MemberStatusClient(
		IConfiguration configuration,
		HttpClient httpClient
	)
	{
		_apiBaseUrl = configuration.GetValue<string>("ApiBaseUrl");
		_httpClient = httpClient;
	}

	public async Task<int> CountMembersWithStatusAsync(
		int organizationId,
		int year,
		int month,
		MemberStatus status
	)
	{
		string url = $"{_apiBaseUrl}api/memberstatuses/count-members-with-status" +
			$"?organizationId={organizationId}&year={year}&month={month}&status={status}";

		HttpResponseMessage response = await _httpClient.GetAsync(url);

		await ApiErrorResponseHandler.EnsureSuccessAsync(
			response, "No se pudo obtener la cantidad de socios por estado.");

		AmountResponse? amount = await response.Content.ReadFromJsonAsync<AmountResponse>();

		if (amount is null)
		{
			throw new InvalidOperationException($"Respuesta vacía de {url}");
		}

		return amount.Amount;
	}

	public async Task<int> CountFirstTimeSignupsAsync(
		int organizationId,
		int year,
		int month
	)
	{
		string url = $"{_apiBaseUrl}api/memberstatuses/count-first-time-signups" +
			$"?organizationId={organizationId}&year={year}&month={month}";

		HttpResponseMessage response = await _httpClient.GetAsync(url);

		await ApiErrorResponseHandler.EnsureSuccessAsync(
			response, "No se pudo obtener la cantidad de altas del período.");

		AmountResponse? amount = await response.Content.ReadFromJsonAsync<AmountResponse>();

		if (amount is null)
		{
			throw new InvalidOperationException($"Respuesta vacía de {url}");
		}

		return amount.Amount;
	}

	public async Task<int> CountFirstTimeCancellationsAsync(
		int organizationId,
		int year,
		int month
	)
	{
		string url = $"{_apiBaseUrl}api/memberstatuses/count-first-time-cancellations" +
			$"?organizationId={organizationId}&year={year}&month={month}";

		HttpResponseMessage response = await _httpClient.GetAsync(url);

		await ApiErrorResponseHandler.EnsureSuccessAsync(
			response, "No se pudo obtener la cantidad de bajas del período.");

		AmountResponse? amount = await response.Content.ReadFromJsonAsync<AmountResponse>();

		if (amount is null)
		{
			throw new InvalidOperationException($"Respuesta vacía de {url}");
		}

		return amount.Amount;
	}
}
