namespace CourtSide.Services.Core.Contracts
{
    using CourtSide.ViewModels.Players;

    public interface IPlayerService
    {
        public Task<Guid> CreatePlayerAsync(PlayerFormViewModel playerForm);

        public Task<bool> UpdatePlayerAsync(Guid id, PlayerFormViewModel playerForm);

        public Task<bool> SoftDeletePlayerAsync(Guid id);

        public Task<bool> HardDeletePlayerAsync(Guid id);

        public Task<PlayerDetailsViewModel?> GetPlayerDetailsByIdAsync(Guid id);

        public Task<PlayerFormViewModel?> GetPlayerForEditByIdAsync(Guid id);

        public Task<IEnumerable<PlayerInfoViewModel>> GetAllMensPlayersForIndexAsync();

        public Task<IEnumerable<PlayerInfoViewModel>> GetAllWomensPlayersForIndexAsync();

        public Task<IEnumerable<PlayerSelectItemViewModel>> GetPlayersForSelectAsync();

        public Task<IEnumerable<PlayerSelectItemViewModel>> GetPlayersByTournamentIdAsync(Guid tournamentId);

        public Task<IEnumerable<PlayerSelectItemViewModel>> GetPlayersByTourAsync(string tour);

        Task<IEnumerable<PlayerInfoViewModel>> GetAllPlayersAsync(string? searchTerm = null, string? tour = null);
    }
}
