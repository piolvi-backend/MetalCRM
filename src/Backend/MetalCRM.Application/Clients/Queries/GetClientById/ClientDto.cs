namespace MetalCRM.Application.Clients.Queries.GetClientById;

public sealed record ClientDto(
    Guid Id,
    string FullName,
    string PhoneNumber,
    string BankName,
    string DocumentName,
    string DocumentNumber,
    string? CardNumber,
    string? Description,
    DateTime CreatedAt);
