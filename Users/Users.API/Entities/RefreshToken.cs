namespace Users.API.Entities;

public class RefreshToken {
    public int Id { get; private init; }
    public required Guid UserId { get; init; }
    public required string TokenHash { get; init; } = string.Empty;
    public required DateTime ExpiresAt { get; init; }
    public bool IsRevoked { get; set; }
    public DateTime CreatedAt { get; private init; } = DateTime.UtcNow;
}