namespace CourtSide.Web.Areas.Admin.ViewModels
{
    public class UserManagementIndexViewModel
    {
        public IReadOnlyList<UserManagementEntryViewModel> Users { get; set; }
            = Array.Empty<UserManagementEntryViewModel>();

        public IReadOnlyList<string> AvailableRoles { get; set; }
            = Array.Empty<string>();

        public int CurrentPage { get; set; } = 1;

        public int TotalPages { get; set; } = 1;
    }
}
