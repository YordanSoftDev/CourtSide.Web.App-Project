namespace CourtSide.Web.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using CourtSide.Services.Core.Contracts;
    using CourtSide.ViewModels.Players;

    public class PlayersController : BaseController
    {
        private readonly IPlayerService service;

        public PlayersController(IPlayerService service)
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

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Details(Guid id, string? returnUrl = null)
        {
            if (id == Guid.Empty)
            {
                return this.BadRequest();
            }

            PlayerDetailsViewModel? playerDetails = await
                this.service.GetPlayerDetailsByIdAsync(id);

            if (playerDetails == null)
            {
                return this.NotFound();
            }

            this.ViewData["ReturnUrl"] = !string.IsNullOrWhiteSpace(returnUrl) && this.Url.IsLocalUrl(returnUrl)
              ? returnUrl
              : null;

            return this.View(playerDetails);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            PlayerFormViewModel playerForm = new PlayerFormViewModel();

            return this.View(playerForm);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PlayerFormViewModel playerForm)
        {
            if (!this.ModelState.IsValid)
            {
                return this.View(playerForm);
            }

            Guid createdPlayerId = await this.service
                .CreatePlayerAsync(playerForm);

            return this.RedirectToAction(nameof(Details),
                new { id = createdPlayerId });
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(Guid id)
        {
            if (id == Guid.Empty)
            {
                return this.BadRequest();
            }

            PlayerFormViewModel? playerForm = await
                this.service.GetPlayerForEditByIdAsync(id);

            if (playerForm == null)
            {
                return this.NotFound();
            }

            return this.View(playerForm);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, PlayerFormViewModel playerForm)
        {
            if (id == Guid.Empty)
            {
                return this.BadRequest();
            }

            if (!this.ModelState.IsValid)
            {
                return this.View(playerForm);
            }

            bool isUpdated = await this.service
                .UpdatePlayerAsync(id, playerForm);

            if (!isUpdated)
            {
                return this.NotFound();
            }

            return this.RedirectToAction(nameof(Details),
                new { id = id });
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete([FromRoute] Guid? id)
        {
            if (!id.HasValue || id == Guid.Empty)
            {
                return this.BadRequest();
            }

            PlayerDetailsViewModel? playerDetails = await this.service
                .GetPlayerDetailsByIdAsync(id.Value);

            if (playerDetails == null)
            {
                return this.NotFound();
            }

            return this.View(playerDetails);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed([FromRoute] Guid? id)
        {
            if (!id.HasValue || id == Guid.Empty)
            {  
                return this.BadRequest();
            }

            try
            {
                bool isDeleted = await this.service.SoftDeletePlayerAsync(id.Value);

                if (!isDeleted)
                {
                    return this.NotFound();
                }

                return this.RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex) 
            {
                this.TempData["ErrorMessage"] = ex.Message;
                return this.RedirectToAction(nameof(Details), new { id = id.Value });
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Directory(string? searchTerm = null, string? tour = null)
        {
            IEnumerable<PlayerInfoViewModel> players = await this.service
                .GetAllPlayersAsync(searchTerm, tour);

            this.ViewData["SearchTerm"] = searchTerm;
            this.ViewData["SelectedTour"] = tour;

            return this.View(players);
        }
    }
}
