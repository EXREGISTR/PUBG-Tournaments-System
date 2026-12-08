namespace Application.Common.Clients;

public interface IUsersClient {
    Task<bool> Exists(Guid userId, CancellationToken token = default);
    Task<string?> GetUsername(Guid userId, CancellationToken token = default);
}