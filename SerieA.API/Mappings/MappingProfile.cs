using AutoMapper;
using SerieA.API.DTOs.TeamDtos;
using SerieA.API.Entities;
using SerieA.API.DTOs.MatchDtos;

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
    }
}