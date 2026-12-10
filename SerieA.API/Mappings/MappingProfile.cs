using AutoMapper;
using SerieA.API.DTOs.TeamDtos;
using SerieA.API.Entities;
namespace SerieA.API.Mappings;
using SerieA.API.DTOs.MatchDtos;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Team, ResultTeamDto>();
        CreateMap<CreateTeamDto, Team>(MemberList.Source);
        CreateMap<UpdateTeamDto, Team>(MemberList.Source);
        CreateMap<Match, ResultMatchDto>();
    }
}