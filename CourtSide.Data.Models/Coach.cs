namespace CourtSide.Data.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    using Microsoft.EntityFrameworkCore;

    using CourtSide.Data.Common.Models;
    using static CourtSide.Common.ValidationConstants.Coach;

    public class Coach : ISoftDeleteableEntity
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(FirstNameMaxLength)]
        public required string FirstName { get; set; }

        [Required]
        [MaxLength(LastNameMaxLength)]
        public required string LastName { get; set; }

        public bool IsDeleted { get; set; }

        public required Guid PlayerId { get; set; }

        [ForeignKey(nameof(PlayerId))]
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual Player Player { get; set; } = null!;
    }
}
