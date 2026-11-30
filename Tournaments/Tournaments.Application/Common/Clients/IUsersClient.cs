using ExceptionTools;

namespace Application.Common.Clients;

public static class UsersClientExtensions {
    private static readonly ApplicationExceptionFactory UsersExceptionFactory = new(nameof(UsersExceptionFactory));
    
    public static async Task EnsureExistsUser(this IUsersClient usersClient, Guid userId, CancellationToken token = default) {
        var existsTargetUser = await usersClient.Exists(userId, token);
        
        if (!existsTargetUser) {
            throw UsersExceptionFactory.Conflict("UnknownUser", "Unknown target user", new { userId });
        }
    }
}

public interface IUsersClient {
    Task<bool> Exists(Guid userId, CancellationToken token = default);
    Task<string> GetUsername(Guid userId, CancellationToken token = default);
}