using Domain.Common;
using Domain.Common.Extensions;
using Domain.Teams.Invitations;
using Domain.Teams.Members;

namespace Domain.Teams;

public class Team {
    private readonly List<TeamMember> members = [];
    private readonly List<InvitationForTeam> invitations = [];
    
    public Guid Id { get; private init; }
    public string Tag { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string? LogotypeUrl { get; private set; }
    public Region Region { get; private set; }
    public Guid CreatorId { get; private init; }

    public IReadOnlyCollection<InvitationForTeam> Invitations => invitations;
    public IReadOnlyCollection<TeamMember> Members => members;
    
    private Team() { }
    
    public Team(string tag, string title, string? logotypeUrl, Region region, Guid creatorId, string creatorUsername) {
        TeamValidator.EnsureValid(tag, title, logotypeUrl, region);

        Id = Guid.CreateVersion7();
        Tag = tag;
        Title = title;
        LogotypeUrl = logotypeUrl;
        Region = region;
        CreatorId = creatorId;
        
        members.Add(new TeamMember(creatorId, creatorUsername, null, TeamMemberRole.Manager));
    }

    public void InvitePeople(Guid initiatorId, Guid userId, TeamMemberRole role) {
        if (members.All(x => x.Id != initiatorId)) {
            throw ExceptionFactories.Team.Unauthorized("CanNotInvitePeople", "You are not member");
        }
        
        if (invitations.Exists(x => x.ReceiverId == userId)) {
            throw ExceptionFactories.Team.Conflict("UserAlreadyInvited", "This user already invited to team");
        }
        
        var invitation = new InvitationForTeam(Id, initiatorId, userId, role);
        
        invitations.Add(invitation);
    }

    public void AcceptInvitation(Guid userId, string nickname, string? avatarUrl) {
        var invitation = invitations.Find(x => x.ReceiverId == userId);
        
        if (invitation == null) {
            throw ExceptionFactories.Team.Conflict("InvitationNotFound", "You are not invited");
        }

        var teamMember = new TeamMember(userId, nickname, avatarUrl, invitation.Role);
        EnsureNoDuplicateNicknames(nickname, teamMember);
        members.Add(teamMember);
        invitations.RemoveAll(x => x.ReceiverId == userId);
    }

    public void DeleteMember(Guid teamMemberId, Guid initiatorId) {
        EnsureActionPerformingCreator(initiatorId);
        
        var index = members.FindIndex(x => x.Id == teamMemberId);
        if (index == -1) throw ExceptionFactories.TeamMember.NotFound();
        
        members.RemoveAt(index);
    }

    public void EditMember(Guid teamMemberId, string nickname, string? avatarUrl) {
        var member = members.FirstOrDefault(x => x.Id == teamMemberId);

        if (member == null) throw ExceptionFactories.TeamMember.NotFound();

        if (member.Nickname != nickname) {
            EnsureNoDuplicateNicknames(nickname, member);
        }
        
        member.Edit(nickname, avatarUrl);
    }

    public void ChangeRole(Guid teamMemberId, TeamMemberRole role, Guid initiatorId) {
        EnsureActionPerformingCreator(initiatorId);
        
        var member = members.FirstOrDefault(x => x.Id == teamMemberId);

        if (member == null) throw ExceptionFactories.TeamMember.NotFound();
        
        member.Role = role;
    }
    
    public IEnumerable<TeamMember> GetPossiblePlayers() => 
        members.Where(x => x.Role is TeamMemberRole.Player or TeamMemberRole.ReservePlayer or TeamMemberRole.Coach);
    
    public void Edit(string tag, string title, string? logotypeUrl, Region region, Guid initiatorId) {
        EnsureActionPerformingCreator(initiatorId);
        TeamValidator.EnsureValid(tag, title, logotypeUrl, region);
        
        Title = title;
        LogotypeUrl = logotypeUrl;
        Region = region;
    }

    private void EnsureNoDuplicateNicknames(string nickname, TeamMember member) {
        if (members.Any(otherMember => otherMember.Nickname == nickname && otherMember != member)) {
            throw ExceptionFactories.Team.Conflict("NicknameAlreadyExists", "Member with this nickname already exists");
        }
    }
    
    private void EnsureActionPerformingCreator(Guid initiatorId) {
        if (CreatorId != initiatorId) {
            throw ExceptionFactories.Team.Unauthorized("CanBePerformOnlyCreator", "This action can perform only creator");
        }
    }
}