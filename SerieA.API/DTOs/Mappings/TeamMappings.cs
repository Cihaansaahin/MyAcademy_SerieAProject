using SerieA.API.Entities;

namespace SerieA.API.DTOs.Mappings
{
    public static class TeamMappings
    {
        public static TeamDto ToDto(this Team team)
        {
            return new TeamDto
            {
                Id = team.Id,
                Name = team.Name,
                ShortName = team.ShortName,
                City = team.City,
                Stadium = team.Stadium,
                LogoUrl = team.LogoUrl,
                PrimaryColor = team.PrimaryColor,
                SecondaryColor = team.SecondaryColor
            };
        }
    }
}
