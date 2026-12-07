using Domain.Entities;
using Contracts.Enums;

namespace Application.Services;

public interface IMemberService
{
    Task<Member> AddAsync(Member member);
    Task<Member> UpdateAsync(Member member, MemberStatus previousStatus);
}
