using MetalCRM.Application.Clients.Commands.CreateClient;
using MetalCRM.Application.Common.Interfaces;
using MetalCRM.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace MetalCRM.Infrastructure.Data;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    private const string ClientIdentityIndex = "UX_Clients_PhoneNumber_NormalizedFullName";

    public DbSet<Client> Clients { get; set; }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(150);
            entity.Property(e => e.PhoneNumber).IsRequired().HasMaxLength(12);
            entity.Property(e => e.BankName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.DocumentName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.DocumentNumber).IsRequired().HasMaxLength(50);
            entity.Property(e => e.CardNumber).HasMaxLength(19);
            entity.Property(e => e.Description).HasMaxLength(512);

            entity.Property<string>("NormalizedFullName")
                .HasComputedColumnSql("upper(\"FullName\" COLLATE \"und-x-icu\")", stored: true);
            entity.HasIndex(nameof(Client.PhoneNumber), "NormalizedFullName")
                .HasDatabaseName(ClientIdentityIndex).IsUnique();
        });
    }

    public Task<bool> ClientExistsAsync(string fullName, string phoneNumber, CancellationToken cancellationToken)
    {
        return Clients.AnyAsync(client => client.PhoneNumber == phoneNumber &&
            EF.Property<string>(client, "NormalizedFullName") ==
            EF.Functions.Collate(fullName, "und-x-icu").ToUpper(), cancellationToken);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await base.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException error) when (error.InnerException is PostgresException
               { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: ClientIdentityIndex })
        {
            throw new DuplicateClientException(error);
        }
    }
}
