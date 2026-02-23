using Administration.API.Modules.Users.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Users.Application;
using Users.Application.CreateUser;
using Users.Application.DeleteUser;
using Users.Application.GetUser;

namespace Administration.API.Modules.Users;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;
    
    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetAllUsersAsync()
    {
        var users = await _mediator.Send(new GetAllUsersQuery());
        return Ok(users);
    }

    [HttpGet("{id}", Name = "GetUserByIdAsync")]
    public async Task<ActionResult<UserDto>> GetUserByIdAsync(Guid id)
    {
        var user = await _mediator.Send(new GetUserByIdQuery(id));
        
        if (user == null)
            return NotFound();
        
        return Ok(user);
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> CreateUserAsync(CreateUserCommand command)
    {
        var id = await _mediator.Send(command);
        return CreatedAtRoute(
            "GetUserByIdAsync",
            new { id = id },
            id
        );
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateUserByIdAsync(Guid id, UpdateUserRequest request)
    {
        var command = new UpdateUserByIdCommand(id, request.Name, request.Email);
        
        await _mediator.Send(command);
        
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteUserByIdAsync(Guid id)
    {
        await _mediator.Send(new DeleteUserByIdCommand(id));
        return NoContent();
    }
}