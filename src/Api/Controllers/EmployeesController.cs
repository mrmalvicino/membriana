using Api.Authentication;
using Api.Filters;
using Api.Helpers;
using Contracts.Dtos.Employee;
using Application.Repositories;
using Application.Services;
using AutoMapper;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

[Authorize(Policy = AuthorizationPolicies.Admin)]
public class EmployeesController : BaseController<
    Employee,
    IEmployeeRepository,
    EmployeeReadDto,
    EmployeeCreateDto,
    EmployeeUpdateDto
>
{
    private readonly IEmployeeRepository _repository;
    private readonly IImageService _imageService;
    private readonly IAccountService _accountService;

    /// <summary>
    /// Constructor principal.
    /// </summary>
    public EmployeesController(
        IEmployeeRepository repository,
        IUnitOfWork unitOfWork,
        IImageService imageService,
        IAccountService accountService,
        IUserService userService,
        IMapper mapper
    ) : base(repository, unitOfWork, userService, mapper)
    {
        _repository = repository;
        _imageService = imageService;
        _accountService = accountService;
    }

    [ServiceFilter(typeof(TenancyRouteFilter<Employee, IEmployeeRepository>))]
    public override async Task<ActionResult<EmployeeReadDto>> Get(int id)
    {
        return await base.Get(id);
    }

    [ServiceFilter(typeof(TenancyRouteFilter<Employee, IEmployeeRepository>))]
    public override async Task<ActionResult<EmployeeReadDto>> Update(
        int id,
        [FromBody] EmployeeUpdateDto updateDto
    )
    {
        if (id != updateDto.Id)
        {
            return BadRequest(
                ErrorResponseFactory.Create("El ID de la ruta no coincide con el ID del recurso.")
            );
        }

        var entity = await _repository.GetByIdAsync(id);

        if (entity == null)
        {
            return NotFound(ErrorResponseFactory.Create("El recurso no existe."));
        }

        _mapper.Map(updateDto, entity);
        _imageService.ApplyProfileImage(entity, updateDto.ProfileImageUrl);

        try
        {
            var updated = await _repository.UpdateAsync(entity);
            bool emailChanged = await _accountService.SetEmailAsync(updated);
            await _unitOfWork.SaveChangesAsync();

            if (emailChanged)
            {
                await _accountService.SendConfirmationAsync(updated.User!);
            }

            var readDto = _mapper.Map<EmployeeReadDto>(updated);
            return Ok(readDto);
        }
        catch (ArgumentException ex)
        {
            _unitOfWork.DiscardChanges();
            return BadRequest(ErrorResponseFactory.Create(ex.Message));
        }
        catch (InvalidOperationException ex)
        {
            _unitOfWork.DiscardChanges();
            return Conflict(ErrorResponseFactory.Create(ex.Message));
        }
        catch (KeyNotFoundException ex)
        {
            _unitOfWork.DiscardChanges();
            return NotFound(ErrorResponseFactory.Create(ex.Message));
        }
        catch (ApplicationException ex)
        {
            return StatusCode(
                StatusCodes.Status502BadGateway,
                ErrorResponseFactory.Create(ex.Message)
            );
        }
        catch (DbUpdateException ex) when (
            DbUpdateExceptionHelper.TryCreateConflictMessage(ex, out var message)
        )
        {
            _unitOfWork.DiscardChanges();
            return Conflict(ErrorResponseFactory.Create(message));
        }
    }

    [ServiceFilter(typeof(TenancyRouteFilter<Employee, IEmployeeRepository>))]
    public override async Task<IActionResult> Delete(int id)
    {
        var entity = await _repository.GetByIdAsync(id);

        if (entity == null)
        {
            return NotFound(ErrorResponseFactory.Create("El recurso no existe."));
        }

        _imageService.RemoveProfileImage(entity);
        return await base.Delete(id);
    }
}
