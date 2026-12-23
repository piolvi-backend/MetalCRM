using MetalCRM.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MetalCRM.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Client> Clients { get; }
    Task<bool> ClientExistsAsync(string fullName, string phoneNumber, CancellationToken cancellationToken);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
