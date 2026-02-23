using MediatR;
using Users.Domain;

namespace Users.Application.GetUser;

public record GetAllUsersQuery() :  IRequest<IEnumerable<User>>;