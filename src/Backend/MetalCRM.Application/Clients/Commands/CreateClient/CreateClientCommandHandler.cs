using MediatR;
using MetalCRM.Application.Common.Interfaces;
using MetalCRM.Domain.Entities;

namespace MetalCRM.Application.Clients.Commands.CreateClient;

public class CreateClientCommandHandler(IApplicationDbContext dbContext) : IRequestHandler<CreateClientCommand, Guid>
{
    public async Task<Guid> Handle(CreateClientCommand request, CancellationToken cancellationToken)
    {
        var client = new Client(
            request.FullName,
            request.PhoneNumber,
            request.BankName,
            request.DocumentName,
            request.DocumentNumber,
            request.CardNumber,
            request.Description);

        if (await dbContext.ClientExistsAsync(client.FullName, client.PhoneNumber, cancellationToken))
            throw new DuplicateClientException();

        dbContext.Clients.Add(client);
        await dbContext.SaveChangesAsync(cancellationToken);
        return client.Id;
    }
}
