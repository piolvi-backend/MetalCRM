using System.Text.RegularExpressions;
using MediatR;
using MetalCRM.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MetalCRM.Application.Clients.Queries.GetClients;

public sealed class GetClientsQueryHandler(IApplicationDbContext dbContext)
    : IRequestHandler<GetClientsQuery, ClientsPage>
{
    public async Task<ClientsPage> Handle(GetClientsQuery request, CancellationToken cancellationToken)
    {
        var clients = dbContext.Clients.AsNoTracking();

        if (request.WithCard != request.WithoutCard)
            clients = clients.Where(client => (client.CardNumber != null) == request.WithCard);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = Regex.Replace(request.Search.Trim(), @"\s+", " ").ToUpperInvariant();
            var phone = NormalizePhoneSearch(search);

            clients = clients.Where(client =>
                client.FullName.ToUpper().Contains(search) ||
                client.BankName.ToUpper().Contains(search) ||
                client.PhoneNumber.Contains(phone));
        }

        var totalCount = await clients.CountAsync(cancellationToken);
        var offset = (long)(request.Page - 1) * request.PageSize;
        if (offset >= totalCount)
            return new ClientsPage([], totalCount, request.Page, request.PageSize);

        var items = await clients
            .OrderByDescending(client => client.CreatedAt)
            .ThenBy(client => client.Id)
            .Skip((int)offset)
            .Take(request.PageSize)
            .Select(client => new ClientListItemDto(
                client.Id,
                client.FullName,
                client.PhoneNumber,
                client.BankName,
                client.CardNumber != null,
                client.CreatedAt))
            .ToListAsync(cancellationToken);

        return new ClientsPage(items, totalCount, request.Page, request.PageSize);
    }

    private static string NormalizePhoneSearch(string search)
    {
        var phone = Regex.Replace(search, @"[\s()-]", "");
        if (phone.Length == 0)
            return search;

        return phone.Length == 11 && phone.StartsWith('8') ? "+7" + phone[1..] : phone;
    }
}
