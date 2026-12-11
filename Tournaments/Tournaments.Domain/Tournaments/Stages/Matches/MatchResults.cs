using FluentValidation;

namespace Domain.Tournaments.Stages.Matches;

public record MatchResults {
    public TimeSpan Duration { get; private init; }
    public List<int> ParticipatedGroups { get; private set; } = [];
    public List<TeamStats> TeamsStats { get; private init; } = [];
    
    private MatchResults() { }
    
    public MatchResults(
        TimeSpan duration,
        IEnumerable<int>? participatedGroups,
        List<TeamStats> teamsStats) {
        MatchResultsValidator.EnsureValid(duration, teamsStats);
        
        Duration = duration;
        ParticipatedGroups = participatedGroups != null ? participatedGroups.Order().ToList() : [];
        TeamsStats = teamsStats;
    }
    
    public record TeamStats {
        public Guid TournamentTeamId { get; init; }
        public int Place { get; init; }
        public List<PlayerStats> PlayersStats { get; init; } = [];
        
        private TeamStats() { }
        
        public TeamStats(
            Guid tournamentTeamId,
            int place,
            List<PlayerStats> playersStats) {
            TournamentTeamId = tournamentTeamId;
            Place = place;
            PlayersStats = playersStats;
        }
    }
    
    public record PlayerStats {
        public Guid TournamentTeamMemberId { get; init; }
        public int Kills { get; init; }
        public double Damage { get; init; }
        public int Knockouts { get; init; }
        public int Deaths { get; init; }
        public int Revives { get; init; }
        
        private PlayerStats() { }
        
        public PlayerStats(
            Guid tournamentTeamMemberId, 
            int kills,
            double damage, 
            int knockouts,
            int deaths, 
            int revives) {
            TournamentTeamMemberId = tournamentTeamMemberId;
            Kills = kills;
            Damage = damage; 
            Knockouts = knockouts; 
            Deaths = deaths;
            Revives = revives;
        }
    }

}

internal static class MatchResultsValidator {
    private static readonly Validator validator = new();
    
    public record struct Parameters(
        TimeSpan Duration, 
        List<MatchResults.TeamStats> TeamsStats); 
    
    private class Validator : AbstractValidator<Parameters> {
        public Validator() {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.Duration)
                .InclusiveBetween(TimeSpan.Zero, TimeSpan.FromMinutes(30));

            RuleFor(x => x.TeamsStats)
                .Must(teamsStats => 
                    teamsStats.Count == teamsStats.DistinctBy(y => y.TournamentTeamId).Count());
        }
    }
    
    public static void EnsureValid(
        TimeSpan duration,
        List<MatchResults.TeamStats> teamsStats) =>
        validator.Validate(new Parameters(duration, teamsStats));
}