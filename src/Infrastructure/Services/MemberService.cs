using Application.Repositories;
using Application.Services;
using Domain.Entities;
using Contracts.Enums;

namespace Infrastructure.Services;

public class MemberService : IMemberService
{
	private readonly IUnitOfWork _unitOfWork;
	private readonly IUserService _userService;
	private readonly IBusinessLogger _businessLogger;
	private readonly IAccountService _accountService;

	public MemberService(
		IUnitOfWork unitOfWork,
		IUserService userService,
		IBusinessLogger businessLogger,
		IAccountService accountService
	)
	{
		_unitOfWork = unitOfWork;
		_userService = userService;
		_businessLogger = businessLogger;
		_accountService = accountService;
	}

	public async Task<Member> AddAsync(Member member)
	{
		AppUser loggedUser = await _userService.GetLoggedUserAsync();

		try
		{
			Member createdMember = await _unitOfWork.MemberRepository.AddAsync(member);

			string? organizationReferenceCode =
				await _unitOfWork.OrganizationRepository
				.GetReferenceCodeByIdAsync(createdMember.OrganizationId);

			if (organizationReferenceCode == null)
			{
				throw new InvalidOperationException("Organización no encontrada.");
			}

			MemberStatusEvent createdMemberStatusEvent =
				await _unitOfWork.MemberStatusEventRepository.AddAsync(
				new MemberStatusEvent
				{
					Member = createdMember,
					OrganizationId = createdMember.OrganizationId,
					PreviousStatus = null,
					NewStatus = createdMember.MemberStatus,
					ChangedAtDateTime = DateTime.UtcNow,
					ChangedByUserId = loggedUser.Id
				}
			);

			await _unitOfWork.SaveChangesAsync();

			createdMember =
				await _unitOfWork.MemberRepository.GetByIdAsync(createdMember.Id) ?? createdMember;

			_businessLogger.LogMemberStatusEventCreated(
				createdMemberStatusEvent,
				createdMember,
				loggedUser,
				organizationReferenceCode
			);

			return createdMember;
		}
		catch
		{
			_unitOfWork.DiscardChanges();
			throw;
		}
	}

	public async Task<Member> UpdateAsync(Member member, MemberStatus previousStatus)
	{
		AppUser loggedUser = await _userService.GetLoggedUserAsync();
		Member? currentMember = await _unitOfWork.MemberRepository.GetByIdAsync(member.Id);

		if (currentMember == null)
		{
			throw new KeyNotFoundException("Socio no encontrado.");
		}

		Member updatedMember;
		bool emailChanged;

		try
		{
			updatedMember = await _unitOfWork.MemberRepository.UpdateAsync(member);
			emailChanged = await _accountService.SetEmailAsync(updatedMember);

			string? organizationReferenceCode =
				await _unitOfWork.OrganizationRepository
				.GetReferenceCodeByIdAsync(updatedMember.OrganizationId);

			if (organizationReferenceCode == null)
			{
				throw new InvalidOperationException("Organización no encontrada.");
			}

			MemberStatusEvent createdMemberStatusEvent =
				await _unitOfWork.MemberStatusEventRepository.AddAsync(
				new MemberStatusEvent
				{
					MemberId = updatedMember.Id,
					OrganizationId = updatedMember.OrganizationId,
					PreviousStatus = previousStatus,
					NewStatus = updatedMember.MemberStatus,
					ChangedAtDateTime = DateTime.UtcNow,
					ChangedByUserId = loggedUser.Id
				}
			);

			await _unitOfWork.SaveChangesAsync();

			_businessLogger.LogMemberStatusEventCreated(
				createdMemberStatusEvent,
				updatedMember,
				loggedUser,
				organizationReferenceCode
			);
		}
		catch
		{
			_unitOfWork.DiscardChanges();
			throw;
		}

		if (emailChanged)
		{
			await _accountService.SendConfirmationAsync(updatedMember.User!);
		}

		return await _unitOfWork.MemberRepository.GetByIdAsync(updatedMember.Id) ?? updatedMember;
	}
}
