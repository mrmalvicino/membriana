using Api.Helpers;
using Application.Repositories;
using Application.Services;
using Contracts.Dtos.Authentication;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthenticationController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserService _userService;
    private readonly IAccountService _accountService;
    private readonly IBusinessLogger _businessLogger;

    public AuthenticationController(
        IUnitOfWork unitOfWork,
        IUserService userService,
        IAccountService accountService,
        IBusinessLogger businessLogger
    )
    {
        _unitOfWork = unitOfWork;
        _userService = userService;
        _accountService = accountService;
        _businessLogger = businessLogger;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
    {
        var user = await _unitOfWork.IdentityService.FindByEmail(dto.Email);

        if (user == null)
        {
            return Unauthorized(ErrorResponseFactory.Create("Credenciales inválidas."));
        }

        if (!await _unitOfWork.IdentityService.PasswordIsValid(user, dto.Password))
        {
            return Unauthorized(ErrorResponseFactory.Create("Credenciales inválidas."));
        }

        if (!user.EmailConfirmed)
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                ErrorResponseFactory.Create("Cuenta no confirmada.")
            );
        }

        await _unitOfWork.SaveChangesAsync();
        var token = await _userService.GenerateTokenAsync(user);

        return Ok(
            new LoginResponseDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                Expiration = token.ValidTo
            }
        );
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto dto)
    {
        if (await _unitOfWork.IdentityService.FindByEmail(dto.UserEmail) != null)
        {
            return Conflict(ErrorResponseFactory.Create("Mail de usuario en uso."));
        }

        try
        {
            // Crear organización
            var organization = new Organization
            {
                Active = true,
                Name = dto.OrganizationName,
                Email = dto.OrganizationEmail,
                PricingPlanId = (int)Domain.Enums.PricingPlan.Free,
            };

            organization = await _unitOfWork.OrganizationRepository.AddAsync(organization);

            // Crear usuario con rol Admin
            var user = new AppUser
            {
                UserName = dto.UserEmail,
                Email = dto.UserEmail,
                NormalizedEmail = dto.UserEmail,
                EmailConfirmed = false,
                Organization = organization,
            };

            var result = await _unitOfWork.IdentityService.CreateUser(user, dto.Password);

            if (!result.Succeeded)
            {
                _unitOfWork.DiscardChanges();
                var errors = result.Errors.Select(e => e.Description).ToArray();
                return BadRequest(ErrorResponseFactory.Create(errors));
            }

            var roleResult = await _unitOfWork.IdentityService.AddToRole(user, Contracts.Enums.AppRole.Admin);

            if (!roleResult.Succeeded)
            {
                _unitOfWork.DiscardChanges();
                return BadRequest(ErrorResponseFactory.Create(roleResult.Errors.Select(e => e.Description).ToArray()));
            }

            // Crear empleado asociado al usuario
            var employee = new Employee
            {
                Name = dto.UserName,
                Email = dto.UserEmail,
                Organization = organization,
                User = user,
            };

            await _unitOfWork.EmployeeRepository.AddAsync(employee);

            // Persiste el registro completo antes de enviar el correo de confirmación.

            await _unitOfWork.SaveChangesAsync();

            _businessLogger.LogUserRegistered(user, employee, organization.ReferenceCode);

            await _accountService.SendOrganizationWelcomeAsync(user);

            return Ok(
                new RegisterResponseDto
                {
                    Message = "¡Cuenta creada! Revisá tu correo para confirmar el email.",
                    UserEmail = user.Email!
                }
            );
        }
        catch (DbUpdateException ex) when (
            DbUpdateExceptionHelper.TryCreateConflictMessage(ex, out var message)
        )
        {
            _unitOfWork.DiscardChanges();
            return Conflict(ErrorResponseFactory.Create(message));
        }
        catch (Exception)
        {
            _unitOfWork.DiscardChanges();

            return StatusCode(
                StatusCodes.Status500InternalServerError,
                ErrorResponseFactory.Create("Ocurrió un error inesperado al registrar la cuenta.")
            );
        }
    }

    [HttpPost("resend-confirmation")]
    public async Task<IActionResult> ResendConfirmation(
        [FromBody] ResendConfirmationRequestDto dto
    )
    {
        if (string.IsNullOrWhiteSpace(dto.Email))
        {
            return BadRequest(ErrorResponseFactory.Create("Email inválido."));
        }

        var user = await _unitOfWork.IdentityService.FindByEmail(dto.Email);

        if (user == null)
        {
            return Ok(
                new ResendConfirmationResponseDto
                {
                    Message = "Si el email existe, se enviará una confirmación."
                }
            );
        }

        if (user.EmailConfirmed)
        {
            return Ok(
                new ResendConfirmationResponseDto
                {
                    Message = "El email ya está confirmado."
                }
            );
        }

        await _accountService.SendConfirmationAsync(user);

        return Ok(
            new ResendConfirmationResponseDto
            {
                Message = "Se envió el correo de confirmación."
            }
        );
    }

    [HttpPost("confirm-email")]
    public async Task<IActionResult> ConfirmEmail([FromBody] ConfirmEmailRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.UserId) || string.IsNullOrWhiteSpace(dto.Token))
        {
            return BadRequest(ErrorResponseFactory.Create("Parámetros inválidos."));
        }

        // Buscar usuario
        var user = await _unitOfWork.IdentityService.FindById(dto.UserId);

        if (user == null)
        {
            return BadRequest(ErrorResponseFactory.Create("Usuario no encontrado."));
        }

        if (user.EmailConfirmed)
        {
            return Ok(
                new ConfirmEmailResponseDto
                {
                    Message = "El email ya fue confirmado."
                }
            );
        }

        // Decodificar token
        string decodedToken;

        try
        {
            var decodedBytes = WebEncoders.Base64UrlDecode(dto.Token);
            decodedToken = Encoding.UTF8.GetString(decodedBytes);
        }
        catch
        {
            return BadRequest(ErrorResponseFactory.Create("Token inválido."));
        }

        // Confirmar email
        var result = await _unitOfWork.IdentityService.ConfirmEmail(user, decodedToken);

        if (!result.Succeeded)
        {
            return BadRequest(ErrorResponseFactory.Create("No se pudo confirmar el email."));
        }

        var organizationReferenceCode = await _unitOfWork.OrganizationRepository
            .GetReferenceCodeByIdAsync(user.OrganizationId);

        if (organizationReferenceCode == null)
        {
            return BadRequest(ErrorResponseFactory.Create("Organización no encontrada."));
        }

        await _unitOfWork.SaveChangesAsync();
        _businessLogger.LogEmailConfirmed(user, organizationReferenceCode);

        return Ok(
            new ConfirmEmailResponseDto
            {
                Message = "Email confirmado correctamente."
            }
        );
    }

}
