using Contracts.Dtos.Authentication;
using Mvc.Areas.Admin.ViewModels;
using Mvc.Clients.Helpers;
using Mvc.Clients.Interfaces;
using Contracts.Dtos.User;

namespace Mvc.Clients;

public class UserClient : IUserClient
{
	private const string UserProfileCacheKey = "Mvc.UserProfile";
	private readonly string _apiBaseUrl;
	private readonly HttpClient _httpClient;
	private readonly IHttpContextAccessor _httpContextAccessor;

	public UserClient(
		IConfiguration configuration,
		HttpClient httpClient,
		IHttpContextAccessor httpContextAccessor
	)
	{
		_apiBaseUrl = configuration.GetValue<string>("ApiBaseUrl");
		_httpClient = httpClient;
		_httpContextAccessor = httpContextAccessor;
	}

	public async Task<LoggedUserContextDto> GetLoggedUserContextAsync()
	{
		string url = $"{_apiBaseUrl}api/users/me";
		HttpResponseMessage response = await _httpClient.GetAsync(url);

		await ApiErrorResponseHandler.EnsureSuccessAsync(
			response, "No se pudo obtener el usuario autenticado.");

		LoggedUserContextDto? dto =
			await response.Content.ReadFromJsonAsync<LoggedUserContextDto>();

		if (dto is null)
		{
			throw new InvalidOperationException($"Respuesta vacía de {url}");
		}

		return dto;
	}

	public async Task<UserProfileReadDto> GetUserProfileAsync()
	{
		IDictionary<object, object?>? requestItems = _httpContextAccessor.HttpContext?.Items;

		if (requestItems?[UserProfileCacheKey] is UserProfileReadDto cachedProfile)
		{
			return cachedProfile;
		}

		string url = $"{_apiBaseUrl}api/users/me/profile";
		HttpResponseMessage response = await _httpClient.GetAsync(url);

		await ApiErrorResponseHandler.EnsureSuccessAsync(response, "No se pudo obtener el perfil.");

		UserProfileReadDto? dto = await response.Content.ReadFromJsonAsync<UserProfileReadDto>();

		if (dto is null)
		{
			throw new InvalidOperationException($"Respuesta vacía de {url}");
		}

		if (requestItems != null)
		{
			requestItems[UserProfileCacheKey] = dto;
		}

		return dto;
	}

	public async Task<UserProfileReadDto> UpdateUserProfileAsync(
		UserProfileUpdateDto profileUpdateDto
	)
	{
		string url = $"{_apiBaseUrl}api/users/me/profile";
		HttpResponseMessage response = await _httpClient.PutAsJsonAsync(url, profileUpdateDto);

		await ApiErrorResponseHandler.EnsureSuccessAsync(
			response, "No se pudo actualizar el perfil.");

		UserProfileReadDto? dto = await response.Content.ReadFromJsonAsync<UserProfileReadDto>();

		if (dto is null)
		{
			throw new InvalidOperationException($"Respuesta vacía de {url}");
		}

		IDictionary<object, object?>? requestItems = _httpContextAccessor.HttpContext?.Items;

		if (requestItems != null)
		{
			requestItems[UserProfileCacheKey] = dto;
		}

		return dto;
	}

	public async Task<int> GetOrganizationIdAsync()
	{
		string url = $"{_apiBaseUrl}api/users/me/organization-id";
		HttpResponseMessage response = await _httpClient.GetAsync(url);

		await ApiErrorResponseHandler.EnsureSuccessAsync(
			response, "No se pudo obtener la organización del usuario.");

		int? orgId = await response.Content.ReadFromJsonAsync<int?>();

		if (!orgId.HasValue)
		{
			throw new InvalidOperationException($"Respuesta vacía de {url}");
		}

		return orgId.Value;
	}

	public async Task<List<UserViewModel>> GetAllAsync()
	{
		string url = $"{_apiBaseUrl}api/users";
		HttpResponseMessage response = await _httpClient.GetAsync(url);

		await ApiErrorResponseHandler.EnsureSuccessAsync(
			response, "No se pudo obtener la lista de usuarios.");

		List<UserReadDto> dtos =
			await response.Content.ReadFromJsonAsync<List<UserReadDto>>() ?? new();

		return dtos.Select(
			dto => new UserViewModel
			{
				Id = dto.Id,
				ReferenceCode = dto.ReferenceCode,
				Email = dto.Email,
				EmailConfirmed = dto.EmailConfirmed,
				Role = dto.Role,
				LinkedPersonName = dto.LinkedPersonName,
				LinkedPersonType = dto.LinkedPersonType
			}
		).ToList();
	}

	public async Task<List<UserCandidateViewModel>> GetEligibleMembersAsync()
	{
		string url = $"{_apiBaseUrl}api/users/eligible-members";
		HttpResponseMessage response = await _httpClient.GetAsync(url);

		await ApiErrorResponseHandler.EnsureSuccessAsync(
			response, "No se pudo obtener la lista de socios disponibles.");

		List<UserCandidateDto> dtos =
			await response.Content.ReadFromJsonAsync<List<UserCandidateDto>>() ?? new();

		return dtos.Select(MapCandidate).ToList();
	}

	public async Task<List<UserCandidateViewModel>> GetEligibleEmployeesAsync()
	{
		string url = $"{_apiBaseUrl}api/users/eligible-employees";
		HttpResponseMessage response = await _httpClient.GetAsync(url);

		await ApiErrorResponseHandler.EnsureSuccessAsync(
			response, "No se pudo obtener la lista de empleados disponibles.");

		List<UserCandidateDto> dtos =
			await response.Content.ReadFromJsonAsync<List<UserCandidateDto>>() ?? new();

		return dtos.Select(MapCandidate).ToList();
	}

	public async Task<string> CreateUserForMemberAsync(int memberId)
	{
		string url = $"{_apiBaseUrl}api/users/members/{memberId}";
		HttpResponseMessage response = await _httpClient.PostAsync(url, null);

		await ApiErrorResponseHandler.EnsureSuccessAsync(
			response, "No se pudo crear el usuario para el socio.");

		RegisterResponseDto? dto = await response.Content.ReadFromJsonAsync<RegisterResponseDto>();

		return dto?.Message ?? "Se creó el usuario para el socio.";
	}

	public async Task<string> CreateUserForEmployeeAsync(int employeeId)
	{
		string url = $"{_apiBaseUrl}api/users/employees/{employeeId}";
		HttpResponseMessage response = await _httpClient.PostAsync(url, null);

		await ApiErrorResponseHandler.EnsureSuccessAsync(
			response, "No se pudo crear el usuario para el empleado.");

		RegisterResponseDto? dto = await response.Content.ReadFromJsonAsync<RegisterResponseDto>();

		return dto?.Message ?? "Se creó el usuario para el empleado.";
	}

	public async Task<UserViewModel?> GetByIdAsync(string id)
	{
		string url = $"{_apiBaseUrl}api/users/{id}";
		HttpResponseMessage response = await _httpClient.GetAsync(url);

		if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
		{
			return null;
		}

		await ApiErrorResponseHandler.EnsureSuccessAsync(
			response, "No se pudo obtener el usuario.");

		UserReadDto? dto = await response.Content.ReadFromJsonAsync<UserReadDto>();

		if (dto == null)
		{
			throw new InvalidOperationException(
				"La API devolvió una respuesta vacía al obtener el usuario.");
		}

		return new UserViewModel
		{
			Id = dto.Id,
			ReferenceCode = dto.ReferenceCode,
			Email = dto.Email,
			EmailConfirmed = dto.EmailConfirmed,
			Role = dto.Role,
			LinkedPersonName = dto.LinkedPersonName,
			LinkedPersonType = dto.LinkedPersonType
		};
	}

	public async Task DeleteAsync(string id)
	{
		string url = $"{_apiBaseUrl}api/users/{id}";
		HttpResponseMessage response = await _httpClient.DeleteAsync(url);

		await ApiErrorResponseHandler.EnsureSuccessAsync(
			response, "No se pudo eliminar el usuario.");
	}

	private static UserCandidateViewModel MapCandidate(UserCandidateDto dto)
	{
		return new UserCandidateViewModel
		{
			Id = dto.Id,
			ReferenceCode = dto.ReferenceCode,
			Name = dto.Name,
			Email = dto.Email
		};
	}
}
