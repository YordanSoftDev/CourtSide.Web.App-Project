namespace CourtSide.Web.Controllers
{
    using System.Threading.Tasks;

    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    using CourtSide.Services.Core.Contracts;
    using CourtSide.ViewModels.Tournaments;
    using CourtSide.Web.Validation;

    public class TournamentsController : BaseController
    {
        private readonly ITournamentService service;

        public TournamentsController(ITournamentService tournamentService)
        {
            this.service = tournamentService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Index() //My tournaments
        {
            IEnumerable<TournamentInfoViewModel>? tournaments =
                await this.service
                .GetAllTournamentsForIndexAsync();

            return this.View(tournaments);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Details(Guid id) //Tournament overview
        {
            if (id == Guid.Empty)
            {
                return this.BadRequest();
            }

            TournamentDetailsViewModel? tournamentModel = await this
                .service.GetTournamentDetailsByIdAsync(id);

            if (tournamentModel == null)
            {
                return this.NotFound();
            }

            return this.View(tournamentModel);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create() //Display the form to register a new tournament
        {
            TournamentFormViewModel? model = new TournamentFormViewModel();

            return this.View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create //Process and save the new tournament submission 
            (TournamentFormViewModel model)
        {
            TournamentValidationHelper.ValidateDateRange(model,
                this.ModelState);

            if (!this.ModelState.IsValid)
            {
                return this.View(model);
            }

            Guid createdId = await this.service
                .CreateTournamentAsync(model);
            return this.RedirectToAction(nameof(Details), new { id = createdId });
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(Guid id) //Display the form to edit an existing tournament
        {
            if (id == Guid.Empty)
            {
                return this.BadRequest();
            }

            TournamentFormViewModel? model = await this.service
                .GetTournamentForEditByIdAsync(id);

            if (model == null)
            {
                return this.NotFound();
            }

            return this.View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, TournamentFormViewModel model) //Process and save the updated tournament changes 
        {
            if (id == Guid.Empty)
            {
                return this.BadRequest();
            }

            TournamentValidationHelper.ValidateDateRange(model,
                this.ModelState);

            if (!this.ModelState.IsValid)
            {
                return this.View(model);
            }

            bool isUpdated = await this.service
                .UpdateTournamentAsync(id, model);

            if (!isUpdated)
            {
                return this.NotFound();
            }

            return this.RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete([FromRoute] Guid? id) //Display the delete confirmation page for a tournament
        {
            if (!id.HasValue || id == Guid.Empty)
            {
                return this.BadRequest();
            }

            TournamentDetailsViewModel? tournamentModel = await
                this.service.GetTournamentDetailsByIdAsync(id.Value);

            if (tournamentModel == null)
            {
                return this.NotFound();
            }

            if (tournamentModel.IsActive)
            {
                this.TempData["ErrorMessage"] = "Active tournaments cannot be deleted.";
                return this.RedirectToAction(nameof(Details), new { id });
            }

            return this.View(tournamentModel);
        }

        [HttpPost]
        [ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed([FromRoute] Guid? id) //Process and soft delete the tournament record
        {

            if (!id.HasValue || id == Guid.Empty)
            {
                return this.BadRequest();
            }

            try
            {
                bool isDeleted = await this.service.SoftDeleteTournamentAsync(id.Value);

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
    }
}