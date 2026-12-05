namespace CourtSide.Services.Core.Services
{

    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using AutoMapper;
    using AutoMapper.QueryableExtensions;

    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;

    using CourtSide.Data.Models;
    using CourtSide.Data.Repository.Contracts;
    using CourtSide.Services.Core.Contracts;
    using CourtSide.ViewModels.Tournaments;

    public class TournamentService : ITournamentService
    {
        private readonly ITournamentRepository tournamentRepository;
        private readonly IMapper mapper;
        private readonly ILogger<TournamentService> logger;

        public TournamentService(ITournamentRepository tournamentRepository,
            IMapper mapper, ILogger<TournamentService> logger)
        {
            this.tournamentRepository = tournamentRepository;
            this.mapper = mapper;
            this.logger = logger;
        }

        public async Task<Guid> CreateTournamentAsync(TournamentFormViewModel tournamentForm)
        {
            Tournament newTournament = this.mapper.Map<Tournament>(tournamentForm);

            await this.tournamentRepository.AddAsync(newTournament);
            await this.tournamentRepository.SaveChangesAsync();

            return newTournament.Id;
        }

        public async Task<bool> UpdateTournamentAsync(Guid id, TournamentFormViewModel tournamentForm)
        {
            var tournamentToUpdate = await this.tournamentRepository.All().FirstOrDefaultAsync(m => m.Id == id);

            if (tournamentToUpdate == null)
            {
                return false;
            }

            this.mapper.Map(tournamentForm, tournamentToUpdate);

            await this.tournamentRepository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> SoftDeleteTournamentAsync(Guid id)
        {
            Tournament? tournamentToDelete = await this.tournamentRepository
                .AllWithDeleted()
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tournamentToDelete == null)
            {
                return false;
            }

            if (tournamentToDelete.IsActive)
            {
                throw new InvalidOperationException("The tournament cannot be deleted because it is active.");
            }

            if (tournamentToDelete.IsDeleted)
            {
                this.logger.LogWarning("Soft delete was performed for an already deleted tournament. Entity Id: {TournamentId}", id);
                return true;
            }

            try
            {
                this.tournamentRepository.SoftDelete(tournamentToDelete);
                await this.tournamentRepository.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while soft-deleting tournament with Id {TournamentId}.", id);
                throw;
            }
        }
        public async Task<bool> HardDeleteTournamentAsync(Guid id)
        {
            Tournament? tournamentToDelete = await this.tournamentRepository
                .AllWithDeleted()
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tournamentToDelete == null)
            {
                return false;
            }

            if (tournamentToDelete.IsActive)
            {
                throw new InvalidOperationException("The tournament cannot be permanently deleted because it is active.");
            }

            if (tournamentToDelete.IsDeleted)
            {
                this.logger.LogWarning("Hard delete was performed for soft-deleted tournament. Entity Id: {TournamentId}", id);
            }

            try
            {
                this.tournamentRepository.Remove(tournamentToDelete);
                await this.tournamentRepository.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException ex)
            {
                this.logger.LogError(ex, "Database error while hard-deleting tournament with Id {TournamentId}.", id);
                throw new InvalidOperationException("This tournament cannot be permanently deleted because it has associated venues or match records.", ex);
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while hard-deleting tournament with Id {TournamentId}.", id);
                throw;
            }
        }

        public async Task<TournamentDetailsViewModel?> GetTournamentDetailsByIdAsync(Guid id)
        {
            return await this.tournamentRepository
                .AllAsNoTracking()
                .Where(t => t.Id == id)
                .ProjectTo<TournamentDetailsViewModel>(this.mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        public async Task<TournamentFormViewModel?> GetTournamentForEditByIdAsync(Guid id)
        {
            return await this.tournamentRepository
                .AllAsNoTracking()
                .Where(t => t.Id == id)
                .ProjectTo<TournamentFormViewModel>(this.mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<TournamentInfoViewModel>> GetAllTournamentsForIndexAsync()
        {
            return await this.tournamentRepository
                .AllAsNoTracking()
                .OrderByDescending(t => t.StartDate)
                .ProjectTo<TournamentInfoViewModel>(this.mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<IEnumerable<TournamentSelectItemViewModel>> GetTournamentsByTourWithVenueAsync(string tour)
        {
            return await this.tournamentRepository
             .AllAsNoTracking()
             .Where(t => tour == "ATP"
             ? (t.TournamentType.StartsWith("ATP") ||
               t.TournamentType.EndsWith(" Men"))
             : (t.TournamentType.StartsWith("WTA") ||
               t.TournamentType.Contains("Women")))
                .Select(t => new TournamentSelectItemViewModel
                {
                    Id = t.Id,
                    Name = t.TournamentName,
                    VenueId = t.TournamentVenues.Select(tv => tv.VenueId).FirstOrDefault(),
                    CourtSurface = t.CourtSurface,
                    CourtEnvironment = t.CourtEnvironment
                })
                .OrderBy(t => t.Name)
                .ToListAsync();
        }

        public async Task<Tournament?> GetTournamentByIdAsync(Guid id)
        {
            return await this.tournamentRepository
                .AllAsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id);
        }
    }
}