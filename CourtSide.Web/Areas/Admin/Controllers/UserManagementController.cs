namespace CourtSide.Web.Areas.Admin.Controllers
{
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;

    using CourtSide.Data.Seeding;
    using CourtSide.Web.Areas.Admin.ViewModels;
    using static CourtSide.Common.ApplicationConstants;
    using CourtSide.Web.Areas.Admin.InputModels;

    public class UserManagementController : BaseAdminController
    {
        private const int DefaultPageSize = 10;

        private readonly UserManager<IdentityUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;

        public UserManagementController(
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            this.userManager = userManager;
            this.roleManager = roleManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int pageNumber = 1)
        {
            if (pageNumber < 1)
            {
                pageNumber = 1;
            }

            IQueryable<IdentityUser> orderedUsersQuery = this.userManager.Users
                .OrderBy(u => u.Email)
                .ThenBy(u => u.Id);

            int totalUsers = await orderedUsersQuery.CountAsync();
            int totalPages = Math.Max(1, (int)Math.Ceiling(totalUsers / (double)DefaultPageSize));

            if (pageNumber > totalPages)
            {
                pageNumber = totalPages;
            }

            List<UserManagementEntryViewModel> pagedUsers = await orderedUsersQuery
                .Skip((pageNumber - 1) * DefaultPageSize)
                .Take(DefaultPageSize)
                .Select(u => new UserManagementEntryViewModel
                {
                    Id = u.Id,
                    Email = u.Email ?? "Email not set. Please check user record!"
                })
                .ToListAsync();

            foreach (UserManagementEntryViewModel userVm in pagedUsers)
            {
                IdentityUser? identityUser = await this.userManager.FindByIdAsync(userVm.Id);
                if (identityUser != null)
                {
                    userVm.Roles = await this.userManager.GetRolesAsync(identityUser);
                }
            }

            var viewModel = new UserManagementIndexViewModel
            {
                Users = pagedUsers,
                AvailableRoles = IdentitySeeder.DefaultRoles.ToList(),
                CurrentPage = pageNumber,
                TotalPages = totalPages
            };

            return this.View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignRole(UserRoleInputModel inputModel, int pageNumber = 1)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest();
            }

            IdentityUser? dbUser = await this.userManager.FindByIdAsync(inputModel.UserId);
            if (dbUser == null)
            {
                this.TempData[ErrorNotificationKey] = "The user you are trying to modify no longer exist!";
                return this.RedirectToAction(nameof(Index), new { pageNumber });
            }

            IdentityRole? dbRole = await this.roleManager.FindByNameAsync(inputModel.RoleName);
            if (dbRole == null)
            {
                this.TempData[ErrorNotificationKey] = "The role you are trying to assign no longer exist!";
                return this.RedirectToAction(nameof(Index), new { pageNumber });
            }

            bool userAlreadyInRole = await this.userManager.IsInRoleAsync(dbUser, inputModel.RoleName);
            if (userAlreadyInRole)
            {
                this.TempData[WarningNotificationKey] = "User is already in role!";
                return this.RedirectToAction(nameof(Index), new { pageNumber });
            }

            IdentityResult result = await this.userManager.AddToRoleAsync(dbUser, inputModel.RoleName);
            if (!result.Succeeded)
            {
                this.TempData[ErrorNotificationKey] = "Unexpected error occurred! Please try again later!";
                return this.RedirectToAction(nameof(Index), new { pageNumber });
            }

            this.TempData[SuccessNotificationKey] = "User role assigned successfully!";

            return this.RedirectToAction(nameof(Index), new { pageNumber });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveRole(UserRoleInputModel inputModel, int pageNumber = 1)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest();
            }

            IdentityUser? dbUser = await this.userManager.FindByIdAsync(inputModel.UserId);
            if (dbUser == null)
            {
                this.TempData[ErrorNotificationKey] = "The user you are trying to modify no longer exist!";
                return this.RedirectToAction(nameof(Index), new { pageNumber });
            }

            IdentityRole? dbRole = await this.roleManager.FindByNameAsync(inputModel.RoleName);
            if (dbRole == null)
            {
                this.TempData[ErrorNotificationKey] = "The role you are trying to remove no longer exist!";
                return this.RedirectToAction(nameof(Index), new { pageNumber });
            }

            bool userAlreadyInRole = await this.userManager.IsInRoleAsync(dbUser, inputModel.RoleName);
            if (!userAlreadyInRole)
            {
                this.TempData[WarningNotificationKey] = "User was not in the role that you tried to remove!";
                return this.RedirectToAction(nameof(Index), new { pageNumber });
            }

            IdentityResult result = await this.userManager.RemoveFromRoleAsync(dbUser, inputModel.RoleName);
            if (!result.Succeeded)
            {
                this.TempData[ErrorNotificationKey] = "Unexpected error occurred! Please try again later!";
                return this.RedirectToAction(nameof(Index), new { pageNumber });
            }

            this.TempData[SuccessNotificationKey] = "User role removed successfully!";

            return this.RedirectToAction(nameof(Index), new { pageNumber });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser([FromForm] string? userId, int pageNumber = 1)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return this.BadRequest();
            }

            IdentityUser? dbUser = await this.userManager.FindByIdAsync(userId);
            if (dbUser == null)
            {
                this.TempData[ErrorNotificationKey] = "The user you are trying to modify no longer exist!";
                return this.RedirectToAction(nameof(Index), new { pageNumber });
            }

            IdentityResult result = await this.userManager.DeleteAsync(dbUser);
            if (!result.Succeeded)
            {
                this.TempData[ErrorNotificationKey] = "Unexpected error occurred! Please try again later!";
                return this.RedirectToAction(nameof(Index), new { pageNumber });
            }

            this.TempData[SuccessNotificationKey] = "User deleted successfully!";

            return this.RedirectToAction(nameof(Index), new { pageNumber });
        }
    }
}