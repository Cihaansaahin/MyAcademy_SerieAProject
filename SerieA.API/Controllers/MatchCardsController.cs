using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SerieA.API.Context;
using SerieA.API.DTOs.MatchCardDtos;
using SerieA.API.Entities;

namespace SerieA.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MatchCardsController(SerieADbContext context, IMapper mapper) : ControllerBase
    {
        // GET /api/matchcards?matchId=13
        [HttpGet]
        public async Task<ActionResult<List<ResultMatchCardDto>>> GetAll([FromQuery] int? matchId)
        {
            var query = context.MatchCards.AsQueryable();
            if (matchId is not null)
                query = query.Where(c => c.MatchId == matchId);

            return await query
                .OrderBy(c => c.MatchId).ThenBy(c => c.Minute).ThenBy(c => c.ExtraMinute)
                .ProjectTo<ResultMatchCardDto>(mapper.ConfigurationProvider)
                .ToListAsync();
        }

        // GET /api/matchcards/1
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ResultMatchCardDto>> GetById(int id)
        {
            var card = await FindDtoAsync(id);
            return card is null ? NotFound(Msg($"{id} numaralı kart bulunamadı.")) : card;
        }

        // POST /api/matchcards  -> 201 / 400
        [HttpPost]
        public async Task<ActionResult<ResultMatchCardDto>> Create(CreateMatchCardDto dto)
        {
            var error = await ValidateAsync(dto.MatchId, dto.TeamId, dto.PlayerName, dto.CardType, dto.Minute, dto.ExtraMinute);
            if (error is not null) return BadRequest(Msg(error));

            var card = mapper.Map<MatchCard>(dto);
            context.MatchCards.Add(card);
            await context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = card.Id }, await FindDtoAsync(card.Id));
        }

        // PUT /api/matchcards/1  -> 204 / 400 / 404
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateMatchCardDto dto)
        {
            var card = await context.MatchCards.FindAsync(id);
            if (card is null) return NotFound(Msg($"{id} numaralı kart bulunamadı."));

            var error = await ValidateAsync(dto.MatchId, dto.TeamId, dto.PlayerName, dto.CardType, dto.Minute, dto.ExtraMinute, id);
            if (error is not null) return BadRequest(Msg(error));

            mapper.Map(dto, card);
            await context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE /api/matchcards/1  -> 204 / 404
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var card = await context.MatchCards.FindAsync(id);
            if (card is null) return NotFound(Msg($"{id} numaralı kart bulunamadı."));

            context.MatchCards.Remove(card);
            await context.SaveChangesAsync();
            return NoContent();
        }

        // ---------- Yardımcılar ----------

        // Kart kuralları. cardId: güncellenen kart (kendisi sayılmasın diye)
        private async Task<string?> ValidateAsync(int matchId, int teamId, string playerName, CardType cardType,
            int minute, int? extraMinute, int? cardId = null)
        {
            var match = await context.Matches.FindAsync(matchId);
            if (match is null)
                return $"{matchId} numaralı maç bulunamadı.";

            if (teamId != match.HomeTeamId && teamId != match.AwayTeamId)
                return "Kart gören oyuncunun takımı bu maçta oynamıyor.";

            if (match.Status is not (MatchStatus.Live or MatchStatus.Finished))
                return "Kart sadece canlı veya tamamlanmış maça eklenebilir.";

            if (extraMinute is not null && minute is not (45 or 90))
                return "Uzatma dakikası sadece 45. veya 90. dakikaya eklenebilir.";

            // Oyuncunun bu maçtaki diğer kartları
            var playerCards = await context.MatchCards
                .Where(c => c.MatchId == matchId && c.TeamId == teamId && c.PlayerName == playerName.Trim()
                            && (cardId == null || c.Id != cardId))
                .ToListAsync();

            var red = playerCards.FirstOrDefault(c => c.CardType == CardType.Red);

            if (cardType == CardType.Red && red is not null)
                return "Bu oyuncu bu maçta zaten kırmızı kart gördü.";

            if (cardType == CardType.Yellow && playerCards.Count(c => c.CardType == CardType.Yellow) >= 2)
                return "Bir oyuncu bir maçta en fazla iki sarı kart görebilir.";

            if (red is not null && TimeOf(minute, extraMinute) > TimeOf(red.Minute, red.ExtraMinute))
                return "Kırmızı kart gören oyuncu sonraki dakikalarda kart göremez.";

            return null;
        }

        // 90+2 gibi dakikaları karşılaştırılabilir tek sayıya çevirir: 90+2 -> 9002, 67 -> 6700
        private static int TimeOf(int minute, int? extraMinute) => minute * 100 + (extraMinute ?? 0);

        private Task<ResultMatchCardDto?> FindDtoAsync(int id) =>
            context.MatchCards.Where(c => c.Id == id)
                .ProjectTo<ResultMatchCardDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

        private static object Msg(string message) => new { message };
    }
}
