using Auth.API.Infrastructure;
using Auth.Application.User.Command.CreateAccount;
using Auth.Application.User.Command.Login;
using Auth.Application.User.Queries.UserProfile;
using Auth.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Todo.Libraries.Models;

namespace Auth.API.Endpoints
{
    public class User : EndpointGroupBase
    {
        public override void Map(RouteGroupBuilder groupBuilder)
        {
            groupBuilder.MapIdentityApi<ApplicationUser>();

            groupBuilder.MapPost(Login, "signin")
                .WithSummary("Signin")
                .WithDescription("Signin to application.")
                .Produces<AccessTokenResponse>()
                .Produces<ProblemDetails>(StatusCodes.Status400BadRequest);

            groupBuilder.MapPost(Signup, "signup")
                .WithSummary("Signup")
                .WithDescription("Create new account")
                .Produces<Result>()
                .Produces<ProblemDetails>(StatusCodes.Status400BadRequest);

            groupBuilder.MapGet(Me, "me")
                .WithSummary("User profile")
                .WithDescription("Get the user profile object DTO, if user is logged in.")
                .Produces<UserDto>()
                .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized);
        }

        [ProducesResponseType<AccessTokenResponse>(200, Description = "Get the token model object")]
        [ProducesResponseType<ProblemDetails>(400, Description = "Failed to login")]
        [ProducesResponseType<ProblemDetails>(401, Description = "Unauthorize")]
        async ValueTask<Results<Ok<AccessTokenResponse>, BadRequest, UnauthorizedHttpResult>> Login(ISender sender, LoginCommand command)
        {
            var response = await sender.Send(command);
            return TypedResults.Ok(response);
        }

        [ProducesResponseType<Result>(200, Description = "When user resgistration is completed")]
        [ProducesResponseType<ProblemDetails>(400, Description = "Failed to login")]
        async ValueTask<Results<Created<Result>, BadRequest>> Signup(ISender sender, CreateAccountCommand command)
        {
            var response = await sender.Send(command);
            return response.Succeeded
                ? TypedResults.Created(string.Empty, response)
                : TypedResults.BadRequest();
        }

        [ProducesResponseType<UserDto>(200, Description = "If user is logged in.")]
        [ProducesResponseType<ProblemDetails>(401, Description = "If user is not logged in.")]
        async ValueTask<Results<Ok<UserDto>, UnauthorizedHttpResult>> Me(ISender sender)
        {
            var response = await sender.Send(new UserProfileQuery());
            return TypedResults.Ok(response);
        }
    }
}
