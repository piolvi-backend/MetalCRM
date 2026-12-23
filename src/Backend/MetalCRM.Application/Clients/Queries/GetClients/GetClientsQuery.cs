using System.ComponentModel.DataAnnotations;
using MediatR;

namespace MetalCRM.Application.Clients.Queries.GetClients;

public sealed record GetClientsQuery(
    [MaxLength(150)] string? Search = null,
    bool WithCard = false,
    bool WithoutCard = false,
    [Range(1, int.MaxValue)] int Page = 1,
    [Range(1, 100)] int PageSize = 20) : IRequest<ClientsPage>;
