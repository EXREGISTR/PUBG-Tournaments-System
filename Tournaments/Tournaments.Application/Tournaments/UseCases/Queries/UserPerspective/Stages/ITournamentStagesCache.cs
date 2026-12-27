namespace Application.Tournaments.UseCases.Queries.UserPerspective.Stages;

public interface ITournamentStagesCache {
    public Task<T> LoadOrSave<T>(Guid stageId, int[] groups, Func<Task<T>> provider) where T : class;
    
    public Task ClearForStage(Guid stageId, int[] groups);
}