using AutoMapper;
using Contracts.Dtos.Member;
using Mvc.Clients.Helpers;
using Mvc.Clients.Interfaces;
using Mvc.ViewModels;

namespace Mvc.Clients;

public class MemberClient : IMemberClient
{
	private readonly string _apiBaseUrl;
	private readonly HttpClient _httpClient;
	private readonly IMapper _mapper;

	public MemberClient(
		IConfiguration configuration,
		HttpClient httpClient,
		IMapper mapper
	)
	{
		_apiBaseUrl = configuration.GetValue<string>("ApiBaseUrl");
		_httpClient = httpClient;
		_mapper = mapper;
	}

	public async Task<List<MemberViewModel>> GetAllAsync(int organizationId)
	{
		string url = $"{_apiBaseUrl}api/members?organizationId={organizationId}";
		HttpResponseMessage response = await _httpClient.GetAsync(url);

		await ApiErrorResponseHandler.EnsureSuccessAsync(
			response, "No se pudo obtener la lista de socios.");

		List<MemberReadDto> readDtos =
			await response.Content.ReadFromJsonAsync<List<MemberReadDto>>() ?? new();

		return _mapper.Map<List<MemberViewModel>>(readDtos);
	}

	public async Task<MemberViewModel?> GetByIdAsync(int id)
	{
		string url = $"{_apiBaseUrl}api/members/{id}";
		HttpResponseMessage response = await _httpClient.GetAsync(url);

		if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
		{
			return null;
		}

		await ApiErrorResponseHandler.EnsureSuccessAsync(response, "No se pudo obtener el socio.");

		MemberReadDto? readDto = await response.Content.ReadFromJsonAsync<MemberReadDto>();

		if (readDto == null)
		{
			throw new InvalidOperationException(
				"La API devolvió una respuesta vacía al obtener el socio.");
		}

		return _mapper.Map<MemberViewModel>(readDto);
	}

	public async Task<MemberViewModel?> GetForLoggedUserAsync()
	{
		string url = $"{_apiBaseUrl}api/members/me";
		HttpResponseMessage response = await _httpClient.GetAsync(url);

		if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
		{
			return null;
		}

		await ApiErrorResponseHandler.EnsureSuccessAsync(
			response, "No se pudo obtener el socio autenticado.");

		MemberReadDto? readDto = await response.Content.ReadFromJsonAsync<MemberReadDto>();

		if (readDto == null)
		{
			throw new InvalidOperationException(
				"La API devolvió una respuesta vacía al obtener el socio autenticado.");
		}

		return _mapper.Map<MemberViewModel>(readDto);
	}

	public async Task<MemberViewModel?> CreateAsync(MemberViewModel viewModel)
	{
		MemberCreateDto createDto = _mapper.Map<MemberCreateDto>(viewModel);
		string url = $"{_apiBaseUrl}api/members";
		HttpResponseMessage response = await _httpClient.PostAsJsonAsync(url, createDto);

		await ApiErrorResponseHandler.EnsureSuccessAsync(response, "No se pudo crear el socio.");

		MemberReadDto? readDto = await response.Content.ReadFromJsonAsync<MemberReadDto>();

		if (readDto == null)
		{
			throw new InvalidOperationException(
				"La API devolvió una respuesta vacía al crear el socio.");
		}

		return _mapper.Map<MemberViewModel>(readDto);
	}

	public async Task<MemberViewModel?> UpdateAsync(MemberViewModel viewModel)
	{
		MemberUpdateDto updateDto = _mapper.Map<MemberUpdateDto>(viewModel);
		string url = $"{_apiBaseUrl}api/members/{viewModel.Id}";
		HttpResponseMessage response = await _httpClient.PutAsJsonAsync(url, updateDto);

		await ApiErrorResponseHandler.EnsureSuccessAsync(
			response, "No se pudo actualizar el socio.");

		MemberReadDto? readDto = await response.Content.ReadFromJsonAsync<MemberReadDto>();

		if (readDto == null)
		{
			throw new InvalidOperationException(
				"La API devolvió una respuesta vacía al actualizar el socio.");
		}

		return _mapper.Map<MemberViewModel>(readDto);
	}

	public async Task DeleteAsync(int id)
	{
		string url = $"{_apiBaseUrl}api/members/{id}";
		HttpResponseMessage response = await _httpClient.DeleteAsync(url);
		await ApiErrorResponseHandler.EnsureSuccessAsync(response, "No se pudo eliminar el socio.");
	}
}
