using System.Net;
using System.Net.Http.Json;
using Application.Common.Clients;

namespace Infrastructure.Clients;

internal sealed class UsersClient(HttpClient httpClient) : IUsersClient {
    public async Task<bool> Exists(Guid userId, CancellationToken token = default) {
        var response = await httpClient.GetAsync($"users/exists?userId={userId}", token);
        response.EnsureSuccessStatusCode();
        var existsUser = await response.Content.ReadFromJsonAsync<bool>(token);
        
        return existsUser;
    }

    public async Task<string?> GetUsername(Guid userId, CancellationToken token = default) {
        var response = await httpClient.GetAsync($"users/{userId}/username", token);
        if (response.StatusCode != HttpStatusCode.OK) return null;
        
        var username = await response.Content.ReadAsStringAsync(token);
        return username;
    }
}

internal sealed class MockUsersClient : IUsersClient {
    public Task<bool> Exists(Guid userId, CancellationToken token = default) => 
        Task.FromResult(true);
    
    public Task<string?> GetUsername(Guid userId, CancellationToken token = default) =>
        Task.FromResult($"EXREGISTR{Random.Shared.Next(1, 1000)}");
}
