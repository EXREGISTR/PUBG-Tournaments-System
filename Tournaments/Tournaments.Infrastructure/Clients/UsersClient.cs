using System.Net.Http.Json;
using Application.Common;
using Application.Common.Clients;
using Application.Teams;

namespace Infrastructure.Clients;

internal sealed class UsersClient(HttpClient httpClient) : IUsersClient {
    public async Task<bool> Exists(Guid userId, CancellationToken token = default) {
        var response = await httpClient.GetAsync($"users/exists?userId={userId}", token);
        response.EnsureSuccessStatusCode();
        var existsUser = await response.Content.ReadFromJsonAsync<bool>(token);
        
        return existsUser;
    }

    public async Task<string> GetUsername(Guid userId, CancellationToken token = default) {
        var response = await httpClient.GetAsync($"users/{userId}/username", token);
        response.EnsureSuccessStatusCode();
        var username = await response.Content.ReadAsStringAsync(token);

        return username ?? throw new InvalidOperationException("Fetching username failed");
    }
}

internal sealed class MockUsersClient : IUsersClient {
    public Task<bool> Exists(Guid userId, CancellationToken token = default) => 
        Task.FromResult(true);
    
    public Task<string> GetUsername(Guid userId, CancellationToken token = default) =>
        Task.FromResult($"EXREGISTR{Random.Shared.Next(1, 1000)}");
}
