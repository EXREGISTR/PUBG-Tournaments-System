using Domain.Common;

namespace Domain.Tournaments.Stages.ValueObjects;

public record PointsCalculationRules {
    public record ParameterRule(char Action, int Value);
    
    public List<ParameterRule> PlacementRulesSortedByPlace { get; private init; } = [];

    public ParameterRule KillsRule { get; private init; } = null!;
    
    private PointsCalculationRules() { }

    public int CalculatePlacementPoints(int place) => 
        place <= PlacementRulesSortedByPlace.Count
            ? PlacementRulesSortedByPlace[place - 1].Value 
            : 0;

    public int CalculateKillsPoints(int kills) =>
        KillsRule.Value != 0
            ? KillsRule.Value * kills
            : 0;

    public static PointsCalculationRules Create(
        string[] placementRulesSortedByPlace, string? killsRule) =>
        new PointsCalculationRules {
            KillsRule = Parse(killsRule, nameof(KillsRule)),
            PlacementRulesSortedByPlace = ParsePlaceRules(placementRulesSortedByPlace),
        };

    private static ParameterRule Parse(string? rule, string fieldName) {
        if (rule == null) return new ParameterRule('+', 0);
        
        var errors = new List<string>();
        
        string ruleValueString = rule[1..];
        
        if (int.TryParse(ruleValueString, out int ruleValue)) {
            if (errors.Count == 0) {
                return new ParameterRule('+', ruleValue);
            }
        } else {
            errors.Add($"Invalid value {ruleValueString}");
        }

        throw ExceptionFactories.PointsCalculationRules.Validation(fieldName, errors);
    }

    private static List<ParameterRule> ParsePlaceRules(string[] rules) {
        if (rules.Length > 100) {
            throw ExceptionFactories.PointsCalculationRules.Validation("TooManyPlaces", "Too many places. Max - 100");
        }
        
        var mappedRules = new List<ParameterRule>(rules.Length);

        var errors = new List<string>();
        
        for (int index = 0; index < rules.Length; index++) {
            var rule = rules[index];

            string ruleValueString = rule[1..];
                
            if (int.TryParse(ruleValueString, out var ruleValue)) {
                mappedRules.Add(new ParameterRule('+', ruleValue));
            } else {
                errors.Add($"Invalid value {ruleValueString} at place {index + 1}");
            }
        }

        return errors.Count == 0 
            ? mappedRules 
            : throw ExceptionFactories.PointsCalculationRules.Validation(nameof(PlacementRulesSortedByPlace), errors);
    }
    
    public static readonly PointsCalculationRules Default = new PointsCalculationRules {
        PlacementRulesSortedByPlace = [
            new ParameterRule('+', 10),
            new ParameterRule('+', 6),
            new ParameterRule('+', 5),
            new ParameterRule('+', 4),
            new ParameterRule('+', 3),
            new ParameterRule('+', 2),
            new ParameterRule('+', 1),
            new ParameterRule('+', 1)
        ],
        KillsRule = new ParameterRule('+', 1)
    };
}