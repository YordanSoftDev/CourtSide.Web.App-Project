namespace CourtSide.Data.Models
{
    using System.ComponentModel.DataAnnotations;

    using CourtSide.Data.Common.Models;
    using static CourtSide.Common.ValidationConstants.Country;
    public class Country : ISoftDeleteableEntity
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(NameMaxLength)]
        public required string Name { get; set; }

        //example value "ESP", "SRI"
        [Required]
        [MaxLength(CountryCodeMaxLength)]
        public required string CountryCode { get; set; }

        public bool IsDeleted { get; set; }
    }
}
