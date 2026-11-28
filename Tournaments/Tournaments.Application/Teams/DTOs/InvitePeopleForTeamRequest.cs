using Domain.Teams.Members;

namespace Application.Teams.DTOs;

public record InvitePeopleForTeamRequest(
    Guid UserId, 
    TeamMemberRole Role);