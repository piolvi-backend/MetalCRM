namespace MetalCRM.Application.Clients.Queries.GetClients;

public sealed record ClientsPage(
    IReadOnlyList<ClientListItemDto> Items,
    int TotalCount,
    int Page,
    int PageSize);

public sealed record ClientListItemDto(
    Guid Id,
    string FullName,
    string PhoneNumber,
    string BankName,
    bool HasCard,
    DateTime CreatedAt);
