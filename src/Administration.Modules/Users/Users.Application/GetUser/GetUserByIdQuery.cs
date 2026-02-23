using MediatR;
using Users.Domain;

namespace Users.Application.GetUser;

public record GetUserByIdQuery(Guid Id) : IRequest<User?>;