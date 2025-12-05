using CDM.Domain.Repositories;

namespace CDM.Domain.Common.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IContactMessageRepository ContactMessages { get; }
    IDocumentRepository Documents { get; }
    INewsRepository News { get; }
    IPersonRepository People { get; }
    IPoliticalBlocRepository PoliticalBlocs { get; }
    IUserRepository Users { get; }
    IRoleRepository Roles { get; }
    ISettingRepository Settings { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync();
    Task CommitAsync();
    Task RollbackAsync();
}