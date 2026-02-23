using MediatR;
using Users.Domain;

namespace Users.Application;

public record UpdateUserByIdCommand(Guid Id, string Name, string Email) : IRequest;
