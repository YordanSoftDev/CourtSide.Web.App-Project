namespace CourtSide.Web.Areas.Admin.Controllers
{
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;

    using CourtSide.Data.Seeding;
    using CourtSide.Web.Areas.Admin.ViewModels;

    public class UserManagement : BaseAdminController
    {
        private readonly UserManager<IdentityUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;

        public UserManagement(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            this.userManager = userManager;
            this.roleManager = roleManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IEnumerable<UserManagementEntryViewModel> indexViewModel = await this.userManager
                .Users
                .AsSplitQuery()
                .Select(u => new UserManagementEntryViewModel()
                {
                    Id = u.Id,
                    Email = u.Email ?? "Email not set. Please check user record!",
                })
                .ToArrayAsync();
            foreach (UserManagementEntryViewModel userVm in indexViewModel)
            {
                IdentityUser identityUser = (await this.userManager.FindByIdAsync(userVm.Id))!;
                userVm.Roles = await this.userManager.GetRolesAsync(identityUser);
            }

            this.ViewData["ApplicationRoles"] = IdentitySeeder.DefaultRoles;

            return this.View(indexViewModel);
        }

        //[HttpPost]
        //public async Task<IActionResult> AssignRole(UserRoleInputModel inputModel)
        //{
        //    if (!this.ModelState.IsValid)
        //    {
        //        return this.BadRequest();
        //    }

        //    IdentityUser? dbUser = await this.userManager.FindByIdAsync(inputModel.UserId);
        //    if (dbUser == null)
        //    {
        //        this.TempData[ErrorNotificationKey] = "The user you are trying to modify no longer exist!";
        //        return this.RedirectToAction(nameof(Index));
        //    }

        //    IdentityRole? dbRole = await roleManager.FindByNameAsync(inputModel.RoleName);
        //    if (dbRole == null)
        //    {
        //        this.TempData[ErrorNotificationKey] = "The role you are trying to assign no longer exist!";
        //        return this.RedirectToAction(nameof(Index));
        //    }

        //    bool userAlreadyInRole = await this.userManager.IsInRoleAsync(dbUser, inputModel.RoleName);
        //    if (userAlreadyInRole)
        //    {
        //        this.TempData[WarningNotificationKey] = "User is already in role!";
        //        return this.RedirectToAction(nameof(Index));
        //    }

        //    IdentityResult result = await this.userManager.AddToRoleAsync(dbUser, inputModel.RoleName);
        //    if (!result.Succeeded)
        //    {
        //        this.TempData[ErrorNotificationKey] = "Unexpected error occurred! Please try again later!";
        //        return RedirectToAction(nameof(Index));
        //    }

        //    this.TempData[SuccessNotificationKey] = "User role assigned successfully!";

        //    return this.RedirectToAction(nameof(Index));
        //}

        //[HttpPost]
        //public async Task<IActionResult> RemoveRole(UserRoleInputModel inputModel)
        //{
        //    if (!this.ModelState.IsValid)
        //    {
        //        return this.BadRequest();
        //    }

        //    IdentityUser? dbUser = await this.userManager.FindByIdAsync(inputModel.UserId);
        //    if (dbUser == null)
        //    {
        //        this.TempData[ErrorNotificationKey] = "The user you are trying to modify no longer exist!";
        //        return this.RedirectToAction(nameof(Index));
        //    }

        //    IdentityRole? dbRole = await this.roleManager.FindByNameAsync(inputModel.RoleName);
        //    if (dbRole == null)
        //    {
        //        this.TempData[ErrorNotificationKey] = "The role you are trying to remove no longer exist!";
        //        return this.RedirectToAction(nameof(Index));
        //    }

        //    bool userAlreadyInRole = await this.userManager.IsInRoleAsync(dbUser, inputModel.RoleName);
        //    if (!userAlreadyInRole)
        //    {
        //        this.TempData[WarningNotificationKey] = "User was not in the role that you tried to remove!";
        //        return this.RedirectToAction(nameof(Index));
        //    }

        //    IdentityResult result = await this.userManager.RemoveFromRoleAsync(dbUser, inputModel.RoleName);
        //    if (!result.Succeeded)
        //    {
        //        this.TempData[ErrorNotificationKey] = "Unexpected error occurred! Please try again later!";
        //        return this.RedirectToAction(nameof(Index));
        //    }

        //    this.TempData[SuccessNotificationKey] = "User role removed successfully!";

        //    return this.RedirectToAction(nameof(Index));
        //}

        //[HttpPost]
        //public async Task<IActionResult> DeleteUser([FromForm] string? userId)
        //{
        //    if (string.IsNullOrWhiteSpace(userId))
        //    {
        //        return this.BadRequest();
        //    }

        //    IdentityUser? dbUser = await this.userManager.FindByIdAsync(userId);
        //    if (dbUser == null)
        //    {
        //        this.TempData[ErrorNotificationKey] = "The user you are trying to modify no longer exist!";
        //        return this.RedirectToAction(nameof(Index));
        //    }

        //    IdentityResult result = await this.userManager.DeleteAsync(dbUser);
        //    if (!result.Succeeded)
        //    {
        //        this.TempData[ErrorNotificationKey] = "Unexpected error occurred! Please try again later!";
        //        return this.RedirectToAction(nameof(Index));
        //    }

        //    this.TempData[SuccessNotificationKey] = "User deleted successfully!";

            //return this.RedirectToAction(nameof(Index));
        }
    }
