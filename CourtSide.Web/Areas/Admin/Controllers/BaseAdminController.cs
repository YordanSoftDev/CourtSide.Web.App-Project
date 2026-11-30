namespace CourtSide.Web.Areas.Admin.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    using static Common.RoleConstants;

    [Area("Admin")]
    [Authorize(Roles = AdminRoleName)]
    [AutoValidateAntiforgeryToken]
    public abstract class BaseAdminController : Controller
    {

    }
}