namespace CourtSide.Web.Areas.Admin.InputModels
{
    using System.ComponentModel.DataAnnotations;

    using static CourtSide.Common.ValidationConstants.UserRole;
    public class UserRoleInputModel
    {
        [Required]
        [MaxLength(IdentityUserIdMaxLength)]
        public string UserId { get; set; } = null!;

        [Required]
        [MaxLength(IdentityRoleNameMaxLength)]
        public string RoleName { get; set; } = null!;
    }
}
