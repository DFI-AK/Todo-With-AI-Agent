using Auth.Application.Common.Interfaces;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Todo.Libraries.Models;

namespace Auth.Application.User.Command.CreateAccount
{
    public record CreateAccountCommand : UserDto, IRequest<Result>
    {
        [Required]
        [property: Description("Password for the application")]
        public string? Password { get; init; }
    }

    internal sealed class CreateAccountCommandHandler(IIdentityService identity) : IRequestHandler<CreateAccountCommand, Result>
    {
        private readonly IIdentityService _identityService = identity;

        public async Task<Result> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
        {
            return await _identityService.CreateUserAsync(request, cancellationToken);
        }
    }
}
