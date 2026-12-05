namespace CourtSide.Data.Models
{
    using CourtSide.Common.Models;
    using System.ComponentModel.DataAnnotations;
    using static CourtSide.Common.ValidationConstants.Country;
    public class Country : ISoftDeleteableEntity
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(NameMaxLength)]
        public required string Name { get; set; }

        [Required]
        [MaxLength(CountryCodeMaxLength)]
        public required string CountryCode { get; set; }

        public bool IsDeleted { get; set; }
    }
}
