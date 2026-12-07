using Application.Repositories;
using Application.Services;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _dbContext;
    private IDbContextTransaction? _transaction;
    private readonly IAppUserRepository _appUserRepository;
    private readonly IIdentityService _identityService;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly IMemberStatusEventRepository _memberStatusEventRepository;
    private readonly IOrganizationRepository _organizationRepository;

    public UnitOfWork(
        AppDbContext dbContext,
        IAppUserRepository appUserRepository,
        IIdentityService identityService,
        IEmployeeRepository employeeRepository,
        IMemberRepository memberRepository,
        IMemberStatusEventRepository memberStatusEventRepository,
        IOrganizationRepository organizationRepository
    )
    {
        _dbContext = dbContext;
        _appUserRepository = appUserRepository;
        _identityService = identityService;
        _employeeRepository = employeeRepository;
        _memberRepository = memberRepository;
        _memberStatusEventRepository = memberStatusEventRepository;
        _organizationRepository = organizationRepository;
    }

    public IAppUserRepository AppUserRepository => _appUserRepository;
    public IIdentityService IdentityService => _identityService;
    public IEmployeeRepository EmployeeRepository => _employeeRepository;
    public IMemberRepository MemberRepository => _memberRepository;
    public IMemberStatusEventRepository MemberStatusEventRepository => _memberStatusEventRepository;
    public IOrganizationRepository OrganizationRepository => _organizationRepository;

    public Task<int> SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }

    public void DiscardChanges()
    {
        _dbContext.ChangeTracker.Clear();
    }

    public async Task BeginTransactionAsync()
    {
        if (_transaction != null)
        {
            throw new InvalidOperationException("Ya existe una transacción activa.");
        }

        _transaction = await _dbContext.Database.BeginTransactionAsync();
    }

    public async Task CommitAsync()
    {
        if (_transaction == null)
        {
            throw new InvalidOperationException("No existe una transacción activa.");
        }

        if (_dbContext.ChangeTracker.HasChanges())
        {
            throw new InvalidOperationException("Hay cambios pendientes de persistir.");
        }

        await _transaction.CommitAsync();
        var transaction = _transaction;
        _transaction = null;
        await transaction.DisposeAsync();
    }

    public async Task RollbackAsync()
    {
        try
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
            }
        }
        finally
        {
            if (_transaction != null)
            {
                var transaction = _transaction;
                _transaction = null;
                await transaction.DisposeAsync();
            }
        }
    }
}
