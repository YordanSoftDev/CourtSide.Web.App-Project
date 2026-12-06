using System.ComponentModel.DataAnnotations;

namespace CourtSide.Data.Models
{
    public class ApplicationUser
    {
        [Required]
        [StringLength(50)]
        public string FullName { get; set; } = string.Empty;
    }
}
