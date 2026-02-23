using MediatR;
using Users.Domain;

namespace Users.Application;

public class UpdateUserByIdCommandHandler : IRequestHandler<UpdateUserByIdCommand>
{
    private readonly IUserRepository _userRepository;
    
    public UpdateUserByIdCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task Handle(UpdateUserByIdCommand request, CancellationToken cancellationToken)
    {
        var user = new User(request.Id, request.Name, request.Email);

        await _userRepository.UpdateUserByIdAsync(user.Id, user);
    }
}