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




        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---------- Maç <-> Takım ----------
            // Takımın maçı varsa takım silinemez.
            modelBuilder.Entity<Match>()
                .HasOne(m => m.HomeTeam)
                .WithMany(t => t.HomeMatches)
                .HasForeignKey(m => m.HomeTeamId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Match>()
                .HasOne(m => m.AwayTeam)
                .WithMany(t => t.AwayMatches)
                .HasForeignKey(m => m.AwayTeamId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---------- Gol ----------
            modelBuilder.Entity<MatchGoal>()
                .HasOne(g => g.Match)
                .WithMany(m => m.Goals)
                .HasForeignKey(g => g.MatchId)
                .OnDelete(DeleteBehavior.Cascade);   // Maç silinirse golleri de silinir

            modelBuilder.Entity<MatchGoal>()
                .HasOne(g => g.Team)
                .WithMany()
                .HasForeignKey(g => g.TeamId)
                .OnDelete(DeleteBehavior.Restrict);  // Golü olan takım silinemez

            // ---------- Kart ----------
            modelBuilder.Entity<MatchCard>()
                .HasOne(c => c.Match)
                .WithMany(m => m.Cards)
                .HasForeignKey(c => c.MatchId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MatchCard>()
                .HasOne(c => c.Team)
                .WithMany()
                .HasForeignKey(c => c.TeamId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---------- Oyuncu değişikliği ----------
            modelBuilder.Entity<Substitution>()
                .HasOne(s => s.Match)
                .WithMany(m => m.Substitutions)
                .HasForeignKey(s => s.MatchId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Substitution>()
                .HasOne(s => s.Team)
                .WithMany()
                .HasForeignKey(s => s.TeamId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Team>().HasData(SeedData.Teams);
            modelBuilder.Entity<Match>().HasData(SeedData.Matches);
            modelBuilder.Entity<MatchGoal>().HasData(SeedData.MatchGoals);
            modelBuilder.Entity<MatchCard>().HasData(SeedData.MatchCards);
            modelBuilder.Entity<Substitution>().HasData(SeedData.Substitutions);
        }
    }
}
