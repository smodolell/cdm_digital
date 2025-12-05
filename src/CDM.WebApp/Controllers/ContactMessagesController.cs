using Ardalis.Result;
using CDM.Application.Features.ContactMessages.Commands;
using LiteBus.Commands.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace CDM.WebApp.Controllers;

[Route("api/contact-messages")]
[ApiController]
public class ContactMessagesController : ControllerBase
{
    private readonly ICommandMediator _commandMediator;

    public ContactMessagesController(ICommandMediator commandMediator)
    {
        _commandMediator = commandMediator;
    }

    [HttpPost]
    [ProducesResponseType(typeof(Result<Guid>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Guid>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Result<Guid>>> CreateContactMessage([FromBody] CreateContactMessageCommand command)
    {
        try
        {
            var result = await _commandMediator.SendAsync(command);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }
        catch (Exception ex)
        {
            return BadRequest(Result.Error($"Error al crear el mensaje de contacto: {ex.Message}"));
        }
    }
}
