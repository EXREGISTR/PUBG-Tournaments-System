using Application.Common.Clients;
using ExceptionTools;

namespace Application.Common.Extensions;

public static class UsersClientExtensions {
    private static readonly ApplicationExceptionFactory UsersExceptionFactory = new(nameof(UsersExceptionFactory));
    
    extension(IUsersClient usersClient) {
        public async Task EnsureExistsUser(Guid userId, CancellationToken token = default) {
            var existsTargetUser = await usersClient.Exists(userId, token);
        
            if (!existsTargetUser) {
                throw UsersExceptionFactory.Conflict("UnknownUser", "Unknown target user", new { userId });
            }
        }
    }
}