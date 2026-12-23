using MediatR;
using MetalCRM.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MetalCRM.Application.Clients.Queries.GetClientById;

public sealed class GetClientByIdQueryHandler(IApplicationDbContext dbContext)
    : IRequestHandler<GetClientByIdQuery, ClientDto?>
{
    public Task<ClientDto?> Handle(GetClientByIdQuery request, CancellationToken cancellationToken)
    {
        return dbContext.Clients
            .AsNoTracking()
            .Where(client => client.Id == request.Id)
            .Select(client => new ClientDto(
                client.Id,
                client.FullName,
                client.PhoneNumber,
                client.BankName,
                client.DocumentName,
                client.DocumentNumber,
                client.CardNumber,
                client.Description,
                client.CreatedAt))
            .SingleOrDefaultAsync(cancellationToken);
    }
}
