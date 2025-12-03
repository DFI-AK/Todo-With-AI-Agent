using Todo.Libraries.Models;

namespace Auth.Application.Common.Interfaces
{
    /// <summary>
    /// Defines a contract for generating access tokens for users.
    /// </summary>
    public interface ITokenService
    {
        /// <summary>
        /// Asynchronously creates a new access token for the specified user.
        /// </summary>
        /// <param name="userId">The unique identifier of the user for whom the access token is to be created. Cannot be null or empty.</param>
        /// <param name="cancellation">A cancellation token that can be used to cancel the token creation operation.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains an <see
        /// cref="AccessTokenResponse"/> with the generated access token information.</returns>
        ValueTask<AccessTokenResponse> CreateTokenAsync(string userId, CancellationToken cancellation = default);
    }
}
