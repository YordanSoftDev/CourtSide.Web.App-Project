namespace CourtSide.Data.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    using Microsoft.EntityFrameworkCore;

    using CourtSide.Common.MatchEnumerations;
    using CourtSide.Data.Common.Models;
    using static CourtSide.Common.ValidationConstants.Match;

    public class Match : ISoftDeleteableEntity
    {
        [Key]
        public Guid Id { get; set; }

        public required Guid FirstPlayerId { get; set; }
        [ForeignKey(nameof(FirstPlayerId))]
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual Player FirstPlayer { get; set; } = null!;

        public required Guid SecondPlayerId { get; set; }
        [ForeignKey(nameof(SecondPlayerId))]
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual Player SecondPlayer { get; set; } = null!;

        [Required]
        [Column(TypeName = "datetime2")]
        public required DateTime DateTime { get; set; }

        //The variants are Sheduled, In Progress, Completed, Cancelled 
        [MaxLength(MatchStatusMaxLength)]
        public required MatchStatus MatchStatus { get; set; }

        [MaxLength(MatchRoundMaxLength)]
        public required MatchRound MatchRound { get; set; }

        //The variants are Singles or Doubles
        public Discipline Discipline { get; set; } 

        public required Guid CourtId { get; set; }

        [ForeignKey(nameof(CourtId))]
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual Court Court { get; set; } = null!;

        //The variants are Grass, Clay, Hard and Carpet
        [MaxLength(CourtSurfaceMaxLength)]
        public required CourtSurface CourtSurface { get; set; }

        //The variants are Indoor and Outdoor
        [MaxLength(CourtEnvironmentMaxLength)]
        public required CourtEnvironment CourtEnvironment { get; set; }

        public bool IsDeleted { get; set; }

        //The venue(tennis club or a stadium)
        //where the match will be played or was played
        public required Guid VenueId { get; set; }
        [ForeignKey(nameof(VenueId))]
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual Venue Venue { get; set; } = null!;

        public required Guid TournamentId { get; set; }
        [ForeignKey(nameof(TournamentId))]
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual Tournament Tournament { get; set; } = null!;

        [MaxLength(ScoreResultMaxLength)]
        public string? ScoreResult { get; set; }

        public Guid? WinnerId { get; set; }
        [ForeignKey(nameof(WinnerId))]
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual Player? Winner { get; set; }
    }
}
