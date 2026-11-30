using Application.Common;
using Application.Common.Repositories.Tournaments;
using Application.Tournaments.Extensions;
using Domain.Common;
using Domain.Common.Extensions;
using Domain.Tournaments;
using Domain.Tournaments.ValueObjects;
using MediatR;

namespace Application.Tournaments.UseCases.Queries.OrganizerPerspective;

public static class GetTournamentForOrganizer {
    public record Request(Guid TournamentId) : IRequest<TournamentView>;
    
    public record TournamentView( 
        Guid Id,
        TournamentInformation Information,
        TournamentRules Rules,
        TournamentState State,
        DateTime CreatedAt,
        DateTime? LastEditedAt);

    internal sealed class Handler(
        IUserContext userContext,
        ITournamentsQueryRepository repository) 
        : IRequestHandler<Request, TournamentView> {
        public async Task<TournamentView> Handle(Request request, CancellationToken cancellationToken) {
            Guid organizerId = userContext.GetUserId();
            await repository.EnsureIsOrganizerOfTournament(request.TournamentId, organizerId, cancellationToken);
            
            TournamentView? view = await repository.GetTournament(
                request.TournamentId, 
                x => new TournamentView(
                    x.Id,
                    x.Information,
                    x.Rules,
                    x.State,
                    x.CreatedAt,
                    x.LastEditedAt),
                cancellationToken);

            if (view == null) throw ExceptionFactories.Tournament.NotFound();
            
            return view;
        }
    }
}