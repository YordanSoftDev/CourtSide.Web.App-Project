namespace CourtSide.Services.Core.Services
{
    using AutoMapper;
    using AutoMapper.QueryableExtensions;

    using Microsoft.AspNetCore.Mvc.Rendering;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;

    using CourtSide.Data.Models;
    using CourtSide.Data.Repository.Contracts;
    using CourtSide.Services.Core.Contracts;
    using CourtSide.ViewModels.Matches;
    using CourtSide.ViewModels.Players;
    using CourtSide.ViewModels.Tournaments;

    public class MatchService : IMatchService
    {
        private readonly IMapper mapper;
        private readonly IPlayerService playerService;
        private readonly ITournamentService tournamentService;
        private readonly IMatchRepository matchRepository;
        private readonly ILogger<MatchService> logger;


        public MatchService(
        IMapper mapper, IPlayerService playerService, ITournamentService tournamentService, IMatchRepository matchRepository, ILogger<MatchService> logger)
        {
            this.mapper = mapper;
            this.playerService = playerService;
            this.tournamentService = tournamentService;
            this.matchRepository = matchRepository;
            this.logger = logger;
        }

        public async Task<Guid> CreateMatchAsync(MatchFormViewModel matchForm)
        {
            if (!matchForm.TournamentId.HasValue)
            {
                throw new ArgumentException("TournamentId is required.", nameof(matchForm));
            }

            Tournament tournament = await this.tournamentService.GetTournamentByIdAsync(matchForm.TournamentId.Value)
                ?? throw new KeyNotFoundException($"Tournament with Id '{matchForm.TournamentId.Value}' was not found.");

            Match newMatch = this.mapper.Map<Match>(matchForm);

            newMatch.CourtSurface = tournament.CourtSurface;
            newMatch.CourtEnvironment = tournament.CourtEnvironment;

            await this.matchRepository.AddAsync(newMatch);
            await this.matchRepository.SaveChangesAsync();

            return newMatch.Id;
        }

        public async Task<bool> UpdateMatchAsync(Guid id, MatchFormViewModel matchForm)
        {
            if (!matchForm.TournamentId.HasValue)
            {
                throw new ArgumentException("TournamentId is required.", nameof(matchForm));
            }

            Match? matchToUpdate = await this.matchRepository.All().FirstOrDefaultAsync(m => m.Id == id); 

            if (matchToUpdate == null)
            {
                return false;
            }

            Tournament tournament = await this.tournamentService.GetTournamentByIdAsync(matchForm.TournamentId.Value)
            ?? throw new KeyNotFoundException($"Tournament with Id '{matchForm.TournamentId.Value}' was not found.");

            this.mapper.Map(matchForm, matchToUpdate);

            matchToUpdate.CourtSurface = tournament.CourtSurface;
            matchToUpdate.CourtEnvironment = tournament.CourtEnvironment;

            await this.matchRepository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> SoftDeleteMatchAsync(Guid id)
        {
            Match? matchToDelete = await this.matchRepository
                .AllWithDeleted()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (matchToDelete == null)
            {
                return false;
            }

            if (matchToDelete.IsDeleted)
            {
                this.logger.LogWarning("Soft delete was performed for an already deleted match. Entity Id: {MatchId}", id);
                return true;
            }

            try
            {
                this.matchRepository.SoftDelete(matchToDelete);
                await this.matchRepository.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while soft-deleting match with Id {MatchId}.", id);
                throw;
            }
        }

        public async Task<bool> HardDeleteMatchAsync(Guid id)
        {
            Match? matchToDelete = await this.matchRepository
                .AllWithDeleted()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (matchToDelete == null)
            {
                return false;
            }

            if (matchToDelete.IsDeleted)
            {
                this.logger.LogWarning("Hard delete was performed for soft-deleted match. Entity Id: {MatchId}", id);
            }

            try
            {
                this.matchRepository.Remove(matchToDelete);
                await this.matchRepository.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while hard-deleting match with Id {MatchId}.", id);
                throw;
            }
        }

        public async Task<MatchDetailsViewModel?> GetMatchDetailsByIdAsync(Guid id)
        {
            return await this.matchRepository
                .AllAsNoTracking()
                .Where(m => m.Id == id)
                .ProjectTo<MatchDetailsViewModel>(this.mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }
        public async Task<MatchFormViewModel?> GetMatchForEditByIdAsync(Guid id)
        {
            return await this.matchRepository
                .AllAsNoTracking()
                .Where(m => m.Id == id)
                .ProjectTo<MatchFormViewModel>(this.mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<MatchInfoViewModel>> GetAllMatchesForIndexAsync()
        {
            return await this.matchRepository
                .AllAsNoTracking()
               .OrderByDescending(m => m.DateTime)
               .ThenByDescending(m => m.Id)
               .ProjectTo<MatchInfoViewModel>(this.mapper.ConfigurationProvider)
               .ToListAsync();
        }

        public async Task PopulateMatchFormViewModelAsync(MatchFormViewModel model)
        {
            IEnumerable<PlayerSelectItemViewModel> players;

            if (!string.IsNullOrWhiteSpace(model.Tour))
            {
                model.Tournaments = await this.tournamentService.GetTournamentsByTourWithVenueAsync(model.Tour)
                    ?? Enumerable.Empty<TournamentSelectItemViewModel>();

                players = await this.playerService.GetPlayersByTourAsync(model.Tour)
                    ?? Enumerable.Empty<PlayerSelectItemViewModel>();
            }
            else
            {
                model.Tournaments = Enumerable.Empty<TournamentSelectItemViewModel>();

                players = await this.playerService.GetPlayersForSelectAsync()
                    ?? Enumerable.Empty<PlayerSelectItemViewModel>();
            }

            model.Players = this.mapper.Map<IEnumerable<SelectListItem>>(players);
        }
    }
}

