using Auth.Application.User.Command.CreateAccount;
using Todo.Libraries.Models;

namespace Auth.Application.Common.Interfaces
{
    /// <summary>
    /// Defines the contract for identity-related operations, including retrieving user details, creating user accounts,
    /// and deleting users asynchronously.
    /// </summary>
    /// <remarks>Implementations of this interface should ensure thread safety and proper validation of input
    /// parameters. All operations are asynchronous and support cancellation via a CancellationToken. The interface is
    /// intended for use in scenarios where user management and identity operations are required, such as authentication
    /// systems or account administration modules.</remarks>
    public interface IIdentityService
    {
        /// <summary>
        /// Asynchronously retrieves the user details for the specified user identifier.
        /// </summary>
        /// <param name="userId">The unique identifier of the user to retrieve. Cannot be null or empty.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>A ValueTask that represents the asynchronous operation. The result contains a UserDto with the user's
        /// details if found; otherwise, null.</returns>
        ValueTask<UserDto?> GetUserAsync(string userId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Asynchronously creates a new user account based on the specified command.
        /// </summary>
        /// <param name="command">An object containing the details required to create the user account. Cannot be null.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>A ValueTask that represents the asynchronous operation. The result contains information about the success or
        /// failure of the account creation.</returns>
        ValueTask<Result> CreateUserAsync(CreateAccountCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Asynchronously deletes the user identified by the specified user ID.
        /// </summary>
        /// <param name="userId">The unique identifier of the user to delete. Cannot be null or empty.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the delete operation.</param>
        /// <returns>A ValueTask that represents the asynchronous delete operation. The result indicates whether the deletion was
        /// successful and may contain error information if the operation fails.</returns>
        ValueTask<Result> DeleteAsync(string userId, CancellationToken cancellationToken = default);
    }
}
