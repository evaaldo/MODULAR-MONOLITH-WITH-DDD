using MediatR;

namespace Users.Application.DeleteUser;

public class DeleteUserByIdCommandHandler : IRequestHandler<DeleteUserByIdCommand>
{
    private readonly IUserRepository _userRepository;

    public DeleteUserByIdCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task Handle(DeleteUserByIdCommand request, CancellationToken cancellationToken)
    {
        await _userRepository.DeleteUserByIdAsync(request.Id);
    }
}