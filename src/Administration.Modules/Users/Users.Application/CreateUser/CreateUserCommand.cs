using MediatR;

namespace Users.Application.CreateUser;

public record CreateUserCommand(string Name, string Email) : IRequest<Guid>;
