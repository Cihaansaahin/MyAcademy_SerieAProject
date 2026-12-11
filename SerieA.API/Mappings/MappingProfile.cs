using AutoMapper;
using SerieA.API.DTOs.MatchCardDtos;
using SerieA.API.DTOs.MatchDtos;
using SerieA.API.DTOs.MatchGoalDtos;
using SerieA.API.DTOs.SubstitutionDtos;
using SerieA.API.DTOs.TeamDtos;
using SerieA.API.Entities;

namespace SerieA.API.Mappings;


public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Team, ResultTeamDto>();
        CreateMap<CreateTeamDto, Team>(MemberList.Source);
        CreateMap<UpdateTeamDto, Team>(MemberList.Source);


        CreateMap<Match, ResultMatchDto>();
        CreateMap<CreateMatchDto, Match>(MemberList.Source);
        CreateMap<UpdateMatchDto, Match>(MemberList.Source);

        // Match detail: olaylar dakikaya göre sıralı
        CreateMap<Match, ResultMatchDetailDto>()
            .ForMember(d => d.Goals, o => o.MapFrom(s => s.Goals.OrderBy(x => x.Minute).ThenBy(x => x.ExtraMinute)))
            .ForMember(d => d.Cards, o => o.MapFrom(s => s.Cards.OrderBy(x => x.Minute).ThenBy(x => x.ExtraMinute)))
            .ForMember(d => d.Substitutions, o => o.MapFrom(s => s.Substitutions.OrderBy(x => x.Minute).ThenBy(x => x.ExtraMinute)));

        // MatchGoal
        CreateMap<MatchGoal, ResultMatchGoalDto>();
        CreateMap<CreateMatchGoalDto, MatchGoal>(MemberList.Source);
        CreateMap<UpdateMatchGoalDto, MatchGoal>(MemberList.Source);

        // MatchCard
        CreateMap<MatchCard, ResultMatchCardDto>();
        CreateMap<CreateMatchCardDto, MatchCard>(MemberList.Source);
        CreateMap<UpdateMatchCardDto, MatchCard>(MemberList.Source);

        // Substitution
        CreateMap<Substitution, ResultSubstitutionDto>();
        CreateMap<CreateSubstitutionDto, Substitution>(MemberList.Source);
        CreateMap<UpdateSubstitutionDto, Substitution>(MemberList.Source);
    }
}