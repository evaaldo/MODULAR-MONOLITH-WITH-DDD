using MediatR;

namespace Users.Application.DeleteUser;

public record DeleteUserByIdCommand(Guid Id) : IRequest;
