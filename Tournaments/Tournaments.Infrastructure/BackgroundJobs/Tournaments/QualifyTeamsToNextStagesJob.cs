using Application.Tournaments.UseCases.Commands.Stages;
using ExceptionTools;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Polly;
using Polly.Retry;
using Quartz;

namespace Infrastructure.BackgroundJobs.Tournaments;

internal class QualifyTeamsToNextStagesJob(IServiceScopeFactory scopeFactory) : IJob {
    public async Task Execute(IJobExecutionContext context) {
        var tournamentId = context.JobDetail.JobDataMap.GetGuidValue(JobConstants.TournamentId);
        var stageId = context.JobDetail.JobDataMap.GetGuidValue(JobConstants.StageId);
        
        var pipeline = new ResiliencePipelineBuilder()
            .AddRetry(new RetryStrategyOptions {
                MaxRetryAttempts = 3,
                BackoffType = DelayBackoffType.Exponential,
                Delay = TimeSpan.FromSeconds(2),
                UseJitter = true,
                ShouldHandle = new PredicateBuilder()
                    .Handle<Exception>(ex => ex is not BaseApplicationException)
            })
            .Build();

        await pipeline.ExecuteAsync(async ct => {
            using var scope = scopeFactory.CreateScope();
            var sender = scope.ServiceProvider.GetRequiredService<ISender>();
            await sender.Send(new QualifyTeamsToNextStages.Request(tournamentId, stageId), ct);
        });
    }
}