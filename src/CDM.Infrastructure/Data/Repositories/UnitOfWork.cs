using CDM.Domain.Common.Interfaces;
using CDM.Domain.Entities;
using CDM.Domain.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Storage;

namespace CDM.Infrastructure.Data.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;


    public IRoleRepository Roles { get; }

    public IUserRepository Users { get; }

    public ISettingRepository Settings { get; }

    public INewsRepository News { get; }

    public IPersonRepository People { get; }

    public IPoliticalBlocRepository PoliticalBlocs { get; }

    public IDocumentRepository Documents { get; }

    public IContactMessageRepository ContactMessages { get; }

    public UnitOfWork(ApplicationDbContext context, UserManager<User> userManager, RoleManager<Role> roleManager, SignInManager<User> signInManager)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        Settings = new SettingRepository(_context);
        Roles = new RoleRepository(context, roleManager);
        Users = new UserRepository(context, userManager, signInManager);
        News = new NewsRepository(context);
        People = new PersonRepository(context);
        PoliticalBlocs = new PoliticalBlocRepository(context);
        Documents = new DocumentRepository(context);
        ContactMessages = new ContactMessageRepository(context);
    }

    public async Task BeginTransactionAsync()
    {
        if (_transaction == null)
            _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitAsync()
    {
        try
        {
            await _context.SaveChangesAsync();
            if (_transaction != null)
                await _transaction.CommitAsync();
        }
        finally
        {
            await DisposeTransactionAsync();
        }
    }

    public async Task RollbackAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
        }
        await DisposeTransactionAsync();
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task DisposeTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context?.Dispose();
        GC.SuppressFinalize(this);
    }
}