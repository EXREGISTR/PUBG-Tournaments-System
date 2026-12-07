using Domain.Common;

namespace Domain.Tournaments.ValueObjects;

public enum TournamentTier {
    S, A, B, C, D
}

public record TournamentRules {
    public TournamentTeamSize TeamSize { get; private init; } = null!;
    public Region Region { get; private init; }
    public RegistrationInformation? RegistrationInfo { get; private init; }
    public TournamentTier? Tier { get; private init; }
    public DateTime StartDate { get; private init; }
    public DateTime EndDate { get; private init; }
    
    private TournamentRules() { }
    
    public TournamentRules(
        TournamentTeamSize teamSize,
        Region region,
        TournamentTier? tier,
        DateTime startDate,
        int daysDuration,
        RegistrationInformation? registrationInformation,
        DateTime utcNow) {
        EnsureValid(startDate, daysDuration, region, tier, utcNow);
        
        TeamSize = teamSize;
        Region = region;
        Tier = tier;
        RegistrationInfo = registrationInformation;
        StartDate = startDate;
        EndDate = startDate.AddDays(daysDuration);
    }

    private static void EnsureValid(
        DateTime startDate, int daysDuration, 
        Region region, TournamentTier? tier,
        DateTime utcNow) {
        var errors = new List<(string FieldName, ICollection<string> Error)>();

        if (daysDuration is < 0 or > 365) {
            errors.Add(("DaysDuration", ["Days duration must be [0;365]"]));
        }
        
        if (region != Region.Global && tier == TournamentTier.S) {
            errors.Add((nameof(Tier), ["Tier can't be S when tournament is not global"]));
        }
        
        if ((startDate - utcNow).Duration().TotalHours < 8) {
            errors.Add((nameof(StartDate), ["Start date should be later 8 hours from now"]));
        }
        
        if (errors.Count > 0) throw ExceptionFactories.TournamentRules.Validation(errors);
    }

    public bool IsRegional() => Region != Region.Global;
    public bool IsNotSupportRegistration() => !IsSupportRegistration();
    public bool IsSupportRegistration() => RegistrationInfo != null;

    public static TournamentRules CreateDefault(DateTime utcNow) {
        var startDate = utcNow.AddMonths(1);
        return new TournamentRules {
            TeamSize = TournamentTeamSize.FourManSquads,
            Region = Region.Cis,
            RegistrationInfo = null,
            StartDate = startDate,
            EndDate = startDate.AddDays(7),
            Tier = TournamentTier.A
        };
    }
}