namespace CourtSide.Services.Core.Mappings
{
    using AutoMapper;

    using CourtSide.Common.MatchEnumerations;
    using CourtSide.Data.Models;
    using CourtSide.ViewModels.Matches;

    public class MatchProfile : Profile
    {
        public MatchProfile()
        {
            this.CreateMap<MatchFormViewModel, Match>()
                .ForMember(d =>             d.Id,   opt   =>    opt.Ignore())
                .ForMember(d =>         d.IsDeleted,        opt =>  opt.Ignore())
                .ForMember(d =>         d.FirstPlayer,      opt     =>   opt.Ignore ())
                .ForMember(d =>         d.SecondPlayer,         opt     =>      opt.Ignore())
                .ForMember(d =>             d.Court,        opt      => opt.Ignore())
                .ForMember(d =>             d.Venue,        opt      => opt.Ignore())
                .ForMember(d =>         d.Tournament,          opt =>    opt.Ignore    ())
                .ForMember(d =>         d.Winner,       opt     => opt.Ignore())
                .ForMember(d => d.WinnerId, opt => opt.MapFrom(s =>
                  s.MatchStatus == MatchStatus.Completed ? s.WinnerId : null));

            this.CreateMap<Match, MatchFormViewModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Tour, opt => opt.MapFrom(src => src.Tournament != null && src.Tournament.TournamentType != null && src.Tournament.TournamentType.StartsWith("WTA", StringComparison.OrdinalIgnoreCase)
            ? "WTA"
            : "ATP"))
                .ForMember(dest => dest.MatchStatus, opt => opt.MapFrom(src => src.MatchStatus))
                .ForMember(dest => dest.CourtId, opt => opt.MapFrom(src => src.CourtId));

             this.CreateMap<Match, MatchDetailsViewModel>()
                .ForMember(dest => dest.FirstPlayerFullName,
                opt => opt
                .MapFrom(src => $"{src.FirstPlayer.FirstName} " +
                $"{src.FirstPlayer.LastName}"))
                .ForMember(dest => dest.SecondPlayerFullName,
                opt => opt
                .MapFrom(src => $"{src.SecondPlayer.FirstName} " +
                $"{src.SecondPlayer.LastName}"))
                .ForMember(d => d.Tour, opt => opt.MapFrom(s => s.Tournament.TournamentType))
                .ForMember(dest => dest.Discipline,
                opt => opt
                .MapFrom(src => src.Tournament.Discipline))
                .ForMember(d => d.CourtEnvironment, opt => opt.MapFrom(s => s.Tournament.CourtEnvironment))
                .ForMember(dest => dest.VenueName,
                 opt => opt
                .MapFrom(src => src.Tournament.TournamentVenues.Select(tv => tv.Venue.Name).FirstOrDefault() ?? src.Venue.Name))
                .ForMember(dest => dest.TournamentName,
                opt => opt
                .MapFrom(src => src.Tournament.TournamentName))
                .ForMember(dest => dest.MatchFormat,
                opt => opt.MapFrom(src => src.Tournament.MatchFormat))
                .ForMember(dest => dest.TieBreakRule,
                opt => opt.MapFrom(src => src.Tournament.TieBreakRule))
                .ForMember(dest => dest.WinnerFullName,
                opt => opt
                .MapFrom(src => src.Winner != null ? $"{src.Winner.FirstName} " +
                $"{src.Winner.LastName}" : null));

            this.CreateMap<Match, MatchInfoViewModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id)) 
                .ForMember(dest => dest.VenueName, opt => opt.MapFrom(src =>
                    src.Tournament.TournamentVenues.Select(tv => tv.Venue.Name).FirstOrDefault()
                    ?? src.Venue.Name))
                .ForMember(dest => dest.TournamentType,
                opt => opt
                .MapFrom(src => src.Tournament.TournamentType))
                .ForMember(dest => dest.Discipline,
                opt => opt
                .MapFrom(src => src.Tournament.Discipline))
                .ForMember(dest => dest.FirstPlayerFullName,
                opt => opt
                .MapFrom(src => $"{src.FirstPlayer.FirstName} " +
                $"{src.FirstPlayer.LastName}"))
                .ForMember(dest => dest.SecondPlayerFullName,
                opt => opt
                .MapFrom(src => $"{src.SecondPlayer.FirstName} " +
                $"{src.SecondPlayer.LastName}"))
                .ForMember(dest => dest.WinnerFullName,
                opt => opt
                .MapFrom(src => src.Winner != null ? $"{src.Winner.FirstName} " +
                $"{src.Winner.LastName}" : null));
        }
    }
}