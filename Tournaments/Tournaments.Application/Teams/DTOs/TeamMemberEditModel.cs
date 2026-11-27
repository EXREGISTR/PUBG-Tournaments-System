namespace Application.Teams.DTOs;

public record TeamMemberEditModel(
    string Nickname,
    string? AvatarUrl);