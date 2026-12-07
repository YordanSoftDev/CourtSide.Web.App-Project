namespace CourtSide.Web.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    using CourtSide.Services.Core.Contracts;
    using CourtSide.ViewModels.Players;

    public class RankingsController : BaseController
    {
        private readonly IPlayerService service;

        public RankingsController(IPlayerService service)
        {
            this.service = service;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Index(string category = "ATP")
        {
            IEnumerable<PlayerInfoViewModel> players = string.Equals(category, "WTA", StringComparison.OrdinalIgnoreCase)
                ? await this.service.GetAllWomensPlayersForIndexAsync()
                : await this.service.GetAllMensPlayersForIndexAsync();

            return this.View(players);
        }
    }
}