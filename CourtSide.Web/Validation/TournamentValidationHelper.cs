namespace CourtSide.Web.Validation
{
    using Microsoft.AspNetCore.Mvc.ModelBinding;

    using CourtSide.ViewModels.Tournaments;
    using static CourtSide.Common.ApplicationConstants;

    public class TournamentValidationHelper
    {

        public static bool ValidateDateRange(
            TournamentFormViewModel model,
            ModelStateDictionary modelState)
        {
            if (model.StartDate > model.EndDate)
            {
                modelState.AddModelError(
                    nameof(model.EndDate),
                    EndDateEarlierThanStartDateMessage);
                return false;
            }

            return true;
        }
    }
}
