using Microsoft.EntityFrameworkCore;
using SerieA.API.Entities;

namespace SerieA.API.Context
{
    public class SerieADbContext : DbContext
    {
        // Bağlantı ayarları (hangi sunucu, hangi veritabanı) dışarıdan gelir.
        
        public SerieADbContext(DbContextOptions<SerieADbContext> options)
            : base(options)
        {
        }

       
        public DbSet<Team> Teams => Set<Team>();
        public DbSet<Match> Matches => Set<Match>();
        public DbSet<MatchGoal> MatchGoals => Set<MatchGoal>();
        public DbSet<MatchCard> MatchCards => Set<MatchCard>();
        public DbSet<Substitution> Substitutions => Set<Substitution>();
    }
}
