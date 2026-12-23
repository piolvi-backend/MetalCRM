using MediatR;

namespace MetalCRM.Application.Clients.Queries.GetClientById;

public sealed record GetClientByIdQuery(Guid Id) : IRequest<ClientDto?>;
