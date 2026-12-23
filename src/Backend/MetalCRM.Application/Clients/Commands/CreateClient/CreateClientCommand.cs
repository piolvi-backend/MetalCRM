using MediatR;

namespace MetalCRM.Application.Clients.Commands.CreateClient;

public record CreateClientCommand(
    string FullName,
    string PhoneNumber,
    string BankName,
    string DocumentName,
    string DocumentNumber,
    string? CardNumber = null,
    string? Description = null) : IRequest<Guid>;
