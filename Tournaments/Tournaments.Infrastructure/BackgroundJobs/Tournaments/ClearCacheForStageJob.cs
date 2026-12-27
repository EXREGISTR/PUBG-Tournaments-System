using Application.Tournaments.UseCases.Queries.UserPerspective.Stages;
using Quartz;

namespace Infrastructure.BackgroundJobs.Tournaments;

internal class ClearCacheForStageJob(ITournamentStagesCache stagesCache) : IJob {
    public async Task Execute(IJobExecutionContext context) {
        var stageId = context.JobDetail.JobDataMap.GetGuidValue(JobConstants.StageId);
        var rawGroups = context.JobDetail.JobDataMap.GetString(JobConstants.Groups);
        
        var groups = rawGroups?.Split(',').Select(int.Parse).ToArray() ?? [];

        await stagesCache.ClearForStage(stageId, groups);
    }
}