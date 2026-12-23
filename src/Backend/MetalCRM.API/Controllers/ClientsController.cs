using System.ComponentModel.DataAnnotations;
using MediatR;
using MetalCRM.Application.Clients.Commands.CreateClient;
using MetalCRM.Application.Clients.Queries.GetClientById;
using Microsoft.AspNetCore.Mvc;

namespace MetalCRM.API.Controllers;

[ApiController]
[Route("api/clients")]
public class ClientsController(ISender sender) : ControllerBase
{
    [HttpGet("{id:guid}")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    [ProducesResponseType<ClientDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClientDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var client = await sender.Send(new GetClientByIdQuery(id), cancellationToken);
        return client is null ? NotFound() : Ok(client);
    }

    [HttpPost]
    [ProducesResponseType<Guid>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<Guid>> Create([FromBody] CreateClientCommand command, CancellationToken cancellationToken)
    {
        try
        {
            var clientId = await sender.Send(command, cancellationToken);
            return StatusCode(StatusCodes.Status201Created, clientId);
        }
        catch (ValidationException error)
        {
            ModelState.AddModelError(error.ValidationResult.MemberNames.FirstOrDefault() ?? "", error.Message);
            return ValidationProblem(ModelState);
        }
        catch (DuplicateClientException error)
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, detail: error.Message);
        }
    }
}
