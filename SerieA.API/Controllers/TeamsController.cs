using Microsoft.AspNetCore.Mvc;
using SerieA.API.Context;
using SerieA.API.DTOs;
using SerieA.API.DTOs.Mappings;
using Microsoft.EntityFrameworkCore;

namespace SerieA.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeamsController : ControllerBase
    {
        private readonly SerieADbContext _context;
         
        public  TeamsController(SerieADbContext context)
        {
            _context = context;
        }


        // GET: /api/teams
        // Tüm takımları ada göre sıralı döndürür.
        [HttpGet]
        public async Task<ActionResult<List<TeamDto>>> GetAll()
        {
            var teams = await _context.Teams
                .OrderBy(t => t.Name)
                .Select(t => t.ToDto())
                .ToListAsync();

            return Ok(teams);
        }


        // GET: /api/teams/8
        // Tek bir takımı döndürür; yoksa 404.
        [HttpGet("{id:int}")]
        public async Task<ActionResult<TeamDto>> GetById(int id)
        {
            var team = await _context.Teams.FirstOrDefaultAsync(t => t.Id == id);

            if (team is null)
            {
                return NotFound(new { message = $"{id} numaralı takım bulunamadı." });
            }

            return Ok(team.ToDto());
        }
    }
}
