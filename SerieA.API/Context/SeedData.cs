using SerieA.API.Entities;

namespace SerieA.API.Context
{
    public static class SeedData
    { 
        public static readonly Team[] Teams =
       {
        new Team { Id = 1,  Name = "Atalanta",   ShortName = "ATA", City = "Bergamo",       Stadium = "Gewiss Stadium",                PrimaryColor = "#1E6FB8", SecondaryColor = "#111111" },
        new Team { Id = 2,  Name = "Bologna",    ShortName = "BOL", City = "Bologna",       Stadium = "Stadio Renato Dall'Ara",        PrimaryColor = "#1A2F5A", SecondaryColor = "#A21C26" },
        new Team { Id = 3,  Name = "Cagliari",   ShortName = "CAG", City = "Cagliari",      Stadium = "Unipol Domus",                  PrimaryColor = "#A5162B", SecondaryColor = "#0E2A56" },
        new Team { Id = 4,  Name = "Como",       ShortName = "COM", City = "Como",          Stadium = "Stadio Giuseppe Sinigaglia",    PrimaryColor = "#0B3E91", SecondaryColor = "#FFFFFF" },
        new Team { Id = 5,  Name = "Fiorentina", ShortName = "FIO", City = "Firenze",       Stadium = "Stadio Artemio Franchi",        PrimaryColor = "#5B2A86", SecondaryColor = "#FFFFFF" },
        new Team { Id = 6,  Name = "Frosinone",  ShortName = "FRO", City = "Frosinone",     Stadium = "Stadio Benito Stirpe",          PrimaryColor = "#1C4E9A", SecondaryColor = "#FFD200" },
        new Team { Id = 7,  Name = "Genoa",      ShortName = "GEN", City = "Genova",        Stadium = "Stadio Luigi Ferraris",         PrimaryColor = "#A2172E", SecondaryColor = "#002B5C" },
        new Team { Id = 8,  Name = "Inter",      ShortName = "INT", City = "Milano",        Stadium = "San Siro",                      PrimaryColor = "#0A4FA8", SecondaryColor = "#101418" },
        new Team { Id = 9,  Name = "Juventus",   ShortName = "JUV", City = "Torino",        Stadium = "Allianz Stadium",               PrimaryColor = "#16181D", SecondaryColor = "#E8E8E8" },
        new Team { Id = 10, Name = "Lazio",      ShortName = "LAZ", City = "Roma",          Stadium = "Stadio Olimpico",               PrimaryColor = "#8FD3F4", SecondaryColor = "#FFFFFF" },
        new Team { Id = 11, Name = "Lecce",      ShortName = "LEC", City = "Lecce",         Stadium = "Stadio Via del Mare",           PrimaryColor = "#F6D000", SecondaryColor = "#D21F26" },
        new Team { Id = 12, Name = "Milan",      ShortName = "MIL", City = "Milano",        Stadium = "San Siro",                      PrimaryColor = "#C8141E", SecondaryColor = "#111111" },
        new Team { Id = 13, Name = "Monza",      ShortName = "MON", City = "Monza",         Stadium = "U-Power Stadium",               PrimaryColor = "#D2122E", SecondaryColor = "#FFFFFF" },
        new Team { Id = 14, Name = "Napoli",     ShortName = "NAP", City = "Napoli",        Stadium = "Stadio Diego Armando Maradona", PrimaryColor = "#1E9BD7", SecondaryColor = "#0C3C78" },
        new Team { Id = 15, Name = "Parma",      ShortName = "PAR", City = "Parma",         Stadium = "Stadio Ennio Tardini",          PrimaryColor = "#FFD200", SecondaryColor = "#1D3E8A" },
        new Team { Id = 16, Name = "Roma",       ShortName = "ROM", City = "Roma",          Stadium = "Stadio Olimpico",               PrimaryColor = "#8E1F2F", SecondaryColor = "#F0B323" },
        new Team { Id = 17, Name = "Sassuolo",   ShortName = "SAS", City = "Reggio Emilia", Stadium = "Mapei Stadium",                 PrimaryColor = "#00A651", SecondaryColor = "#111111" },
        new Team { Id = 18, Name = "Torino",     ShortName = "TOR", City = "Torino",        Stadium = "Stadio Olimpico Grande Torino", PrimaryColor = "#7E1B1B", SecondaryColor = "#E9D9B0" },
        new Team { Id = 19, Name = "Udinese",    ShortName = "UDI", City = "Udine",         Stadium = "Bluenergy Stadium",             PrimaryColor = "#26282C", SecondaryColor = "#FFFFFF" },
        new Team { Id = 20, Name = "Venezia",    ShortName = "VEN", City = "Venezia",       Stadium = "Stadio Pier Luigi Penzo",       PrimaryColor = "#141414", SecondaryColor = "#F06A1A" }
       };

        public static readonly Match[] Matches =
     {
        // ---------- 11. Hafta (tamamlandı) ----------
        new Match { Id = 1,  Week = 11, MatchDate = new DateTime(2026, 10, 31, 15, 0, 0),  HomeTeamId = 18, AwayTeamId = 10, HomeScore = 1, AwayScore = 1, Status = MatchStatus.Finished, Stadium = "Stadio Olimpico Grande Torino" }, // Torino - Lazio
        new Match { Id = 2,  Week = 11, MatchDate = new DateTime(2026, 10, 31, 18, 0, 0),  HomeTeamId = 16, AwayTeamId = 8,  HomeScore = 1, AwayScore = 2, Status = MatchStatus.Finished, Stadium = "Stadio Olimpico" },               // Roma - Inter
        new Match { Id = 3,  Week = 11, MatchDate = new DateTime(2026, 10, 31, 20, 45, 0), HomeTeamId = 14, AwayTeamId = 1,  HomeScore = 2, AwayScore = 0, Status = MatchStatus.Finished, Stadium = "Stadio Diego Armando Maradona" }, // Napoli - Atalanta
        new Match { Id = 4,  Week = 11, MatchDate = new DateTime(2026, 11, 1, 12, 30, 0),  HomeTeamId = 5,  AwayTeamId = 9,  HomeScore = 0, AwayScore = 2, Status = MatchStatus.Finished, Stadium = "Stadio Artemio Franchi" },        // Fiorentina - Juventus
        new Match { Id = 5,  Week = 11, MatchDate = new DateTime(2026, 11, 1, 15, 0, 0),   HomeTeamId = 2,  AwayTeamId = 12, HomeScore = 1, AwayScore = 3, Status = MatchStatus.Finished, Stadium = "Stadio Renato Dall'Ara" },        // Bologna - Milan
        new Match { Id = 6,  Week = 11, MatchDate = new DateTime(2026, 11, 1, 15, 0, 0),   HomeTeamId = 7,  AwayTeamId = 4,  HomeScore = 0, AwayScore = 1, Status = MatchStatus.Finished, Stadium = "Stadio Luigi Ferraris" },         // Genoa - Como
        new Match { Id = 7,  Week = 11, MatchDate = new DateTime(2026, 11, 1, 18, 0, 0),   HomeTeamId = 15, AwayTeamId = 19, HomeScore = 2, AwayScore = 2, Status = MatchStatus.Finished, Stadium = "Stadio Ennio Tardini" },          // Parma - Udinese
        new Match { Id = 8,  Week = 11, MatchDate = new DateTime(2026, 11, 1, 20, 45, 0),  HomeTeamId = 3,  AwayTeamId = 11, HomeScore = 1, AwayScore = 0, Status = MatchStatus.Finished, Stadium = "Unipol Domus" },                  // Cagliari - Lecce
        new Match { Id = 9,  Week = 11, MatchDate = new DateTime(2026, 11, 2, 18, 30, 0),  HomeTeamId = 13, AwayTeamId = 6,  HomeScore = 1, AwayScore = 1, Status = MatchStatus.Finished, Stadium = "U-Power Stadium" },               // Monza - Frosinone
        new Match { Id = 10, Week = 11, MatchDate = new DateTime(2026, 11, 2, 20, 45, 0),  HomeTeamId = 20, AwayTeamId = 17, HomeScore = 1, AwayScore = 2, Status = MatchStatus.Finished, Stadium = "Stadio Pier Luigi Penzo" },       // Venezia - Sassuolo

        // ---------- 12. Hafta (9 maç tamamlandı, 1 ertelendi) ----------
        new Match { Id = 11, Week = 12, MatchDate = new DateTime(2026, 11, 7, 15, 0, 0),   HomeTeamId = 1,  AwayTeamId = 10, HomeScore = 3, AwayScore = 1, Status = MatchStatus.Finished, Stadium = "Gewiss Stadium" },                // Atalanta - Lazio
        new Match { Id = 12, Week = 12, MatchDate = new DateTime(2026, 11, 7, 18, 0, 0),   HomeTeamId = 9,  AwayTeamId = 14, HomeScore = 1, AwayScore = 1, Status = MatchStatus.Finished, Stadium = "Allianz Stadium" },               // Juventus - Napoli
        new Match { Id = 13, Week = 12, MatchDate = new DateTime(2026, 11, 7, 20, 45, 0),  HomeTeamId = 12, AwayTeamId = 16, HomeScore = 2, AwayScore = 1, Status = MatchStatus.Finished, Stadium = "San Siro" },                      // Milan - Roma  (detaylı maç)
        new Match { Id = 14, Week = 12, MatchDate = new DateTime(2026, 11, 8, 12, 30, 0),  HomeTeamId = 8,  AwayTeamId = 5,  HomeScore = 2, AwayScore = 1, Status = MatchStatus.Finished, Stadium = "San Siro" },                      // Inter - Fiorentina
        new Match { Id = 15, Week = 12, MatchDate = new DateTime(2026, 11, 8, 15, 0, 0),   HomeTeamId = 18, AwayTeamId = 2,  HomeScore = 1, AwayScore = 0, Status = MatchStatus.Finished, Stadium = "Stadio Olimpico Grande Torino" }, // Torino - Bologna
        new Match { Id = 16, Week = 12, MatchDate = new DateTime(2026, 11, 8, 15, 0, 0),   HomeTeamId = 4,  AwayTeamId = 15, HomeScore = 2, AwayScore = 0, Status = MatchStatus.Finished, Stadium = "Stadio Giuseppe Sinigaglia" },    // Como - Parma
        new Match { Id = 17, Week = 12, MatchDate = new DateTime(2026, 11, 8, 20, 45, 0),  HomeTeamId = 19, AwayTeamId = 7,  HomeScore = 1, AwayScore = 1, Status = MatchStatus.Finished, Stadium = "Bluenergy Stadium" },             // Udinese - Genoa
        new Match { Id = 18, Week = 12, MatchDate = new DateTime(2026, 11, 9, 18, 30, 0),  HomeTeamId = 17, AwayTeamId = 3,  HomeScore = 0, AwayScore = 1, Status = MatchStatus.Finished, Stadium = "Mapei Stadium" },                 // Sassuolo - Cagliari
        new Match { Id = 19, Week = 12, MatchDate = new DateTime(2026, 11, 9, 20, 45, 0),  HomeTeamId = 11, AwayTeamId = 13, HomeScore = null, AwayScore = null, Status = MatchStatus.Postponed, Stadium = "Stadio Via del Mare" }, // Lecce - Monza (ertelendi)
        new Match { Id = 20, Week = 12, MatchDate = new DateTime(2026, 11, 9, 20, 45, 0),  HomeTeamId = 6,  AwayTeamId = 20, HomeScore = 2, AwayScore = 1, Status = MatchStatus.Finished, Stadium = "Stadio Benito Stirpe" },          // Frosinone - Venezia

        // ---------- 13. Hafta (oynanmadı) ----------
        new Match { Id = 21, Week = 13, MatchDate = new DateTime(2026, 11, 14, 15, 0, 0),  HomeTeamId = 16, AwayTeamId = 4,  HomeScore = null, AwayScore = null, Status = MatchStatus.NotStarted, Stadium = "Stadio Olimpico" },               // Roma - Como
        new Match { Id = 22, Week = 13, MatchDate = new DateTime(2026, 11, 14, 18, 0, 0),  HomeTeamId = 14, AwayTeamId = 12, HomeScore = null, AwayScore = null, Status = MatchStatus.NotStarted, Stadium = "Stadio Diego Armando Maradona" }, // Napoli - Milan
        new Match { Id = 23, Week = 13, MatchDate = new DateTime(2026, 11, 14, 20, 45, 0), HomeTeamId = 8,  AwayTeamId = 9,  HomeScore = null, AwayScore = null, Status = MatchStatus.NotStarted, Stadium = "San Siro" },                      // Inter - Juventus
        new Match { Id = 24, Week = 13, MatchDate = new DateTime(2026, 11, 15, 12, 30, 0), HomeTeamId = 10, AwayTeamId = 2,  HomeScore = null, AwayScore = null, Status = MatchStatus.NotStarted, Stadium = "Stadio Olimpico" },               // Lazio - Bologna
        new Match { Id = 25, Week = 13, MatchDate = new DateTime(2026, 11, 15, 15, 0, 0),  HomeTeamId = 5,  AwayTeamId = 1,  HomeScore = null, AwayScore = null, Status = MatchStatus.NotStarted, Stadium = "Stadio Artemio Franchi" },        // Fiorentina - Atalanta
        new Match { Id = 26, Week = 13, MatchDate = new DateTime(2026, 11, 15, 15, 0, 0),  HomeTeamId = 7,  AwayTeamId = 18, HomeScore = null, AwayScore = null, Status = MatchStatus.NotStarted, Stadium = "Stadio Luigi Ferraris" },         // Genoa - Torino
        new Match { Id = 27, Week = 13, MatchDate = new DateTime(2026, 11, 15, 18, 0, 0),  HomeTeamId = 3,  AwayTeamId = 19, HomeScore = null, AwayScore = null, Status = MatchStatus.NotStarted, Stadium = "Unipol Domus" },                  // Cagliari - Udinese
        new Match { Id = 28, Week = 13, MatchDate = new DateTime(2026, 11, 15, 20, 45, 0), HomeTeamId = 15, AwayTeamId = 11, HomeScore = null, AwayScore = null, Status = MatchStatus.NotStarted, Stadium = "Stadio Ennio Tardini" },          // Parma - Lecce
        new Match { Id = 29, Week = 13, MatchDate = new DateTime(2026, 11, 16, 18, 30, 0), HomeTeamId = 20, AwayTeamId = 13, HomeScore = null, AwayScore = null, Status = MatchStatus.NotStarted, Stadium = "Stadio Pier Luigi Penzo" },       // Venezia - Monza
        new Match { Id = 30, Week = 13, MatchDate = new DateTime(2026, 11, 16, 20, 45, 0), HomeTeamId = 17, AwayTeamId = 6,  HomeScore = null, AwayScore = null, Status = MatchStatus.NotStarted, Stadium = "Mapei Stadium" }                  // Sassuolo - Frosinone
     };



        public static readonly MatchGoal[] MatchGoals =
      {
        // Maç 13 - Milan 2-1 Roma
        new MatchGoal { Id = 1, MatchId = 13, TeamId = 12, PlayerName = "Rafael Leão",    AssistPlayerName = "Theo Hernández",    Minute = 14 },
        new MatchGoal { Id = 2, MatchId = 13, TeamId = 12, PlayerName = "Olivier Giroud", AssistPlayerName = "Rafael Leão",       Minute = 41 },
        new MatchGoal { Id = 3, MatchId = 13, TeamId = 16, PlayerName = "Tammy Abraham",  AssistPlayerName = "Lorenzo Pellegrini", Minute = 72 },

        // Maç 2 - Roma 1-2 Inter
        new MatchGoal { Id = 4, MatchId = 2, TeamId = 8,  PlayerName = "Lautaro Martínez", AssistPlayerName = "Nicolò Barella",   Minute = 23 },
        new MatchGoal { Id = 5, MatchId = 2, TeamId = 16, PlayerName = "Paulo Dybala",     AssistPlayerName = "Lorenzo Pellegrini", Minute = 51 },
        new MatchGoal { Id = 6, MatchId = 2, TeamId = 8,  PlayerName = "Marcus Thuram",    AssistPlayerName = "Federico Dimarco", Minute = 67 },

        // Maç 14 - Inter 2-1 Fiorentina
        new MatchGoal { Id = 7, MatchId = 14, TeamId = 8, PlayerName = "Lautaro Martínez", AssistPlayerName = "Hakan Çalhanoğlu", Minute = 9 },
        new MatchGoal { Id = 8, MatchId = 14, TeamId = 5, PlayerName = "Moise Kean",       AssistPlayerName = "Albert Gudmundsson", Minute = 55 },
        new MatchGoal { Id = 9, MatchId = 14, TeamId = 8, PlayerName = "Hakan Çalhanoğlu", Minute = 90, ExtraMinute = 1 }   // penaltı, asist yok
      };

        public static readonly MatchCard[] MatchCards =
        {
        // Maç 13 - Milan 2-1 Roma
        new MatchCard { Id = 1, MatchId = 13, TeamId = 16, PlayerName = "Paulo Dybala",     CardType = CardType.Yellow, Minute = 27 },
        new MatchCard { Id = 2, MatchId = 13, TeamId = 16, PlayerName = "Bryan Cristante",  CardType = CardType.Yellow, Minute = 54 },
        new MatchCard { Id = 3, MatchId = 13, TeamId = 12, PlayerName = "Fikayo Tomori",    CardType = CardType.Yellow, Minute = 67 },
        new MatchCard { Id = 4, MatchId = 13, TeamId = 16, PlayerName = "Gianluca Mancini", CardType = CardType.Yellow, Minute = 74 },
        new MatchCard { Id = 5, MatchId = 13, TeamId = 12, PlayerName = "Theo Hernández",   CardType = CardType.Yellow, Minute = 83 },
        new MatchCard { Id = 6, MatchId = 13, TeamId = 16, PlayerName = "Diego Llorente",   CardType = CardType.Red,    Minute = 90, ExtraMinute = 2 },

        // Maç 2 - Roma 1-2 Inter
        new MatchCard { Id = 7, MatchId = 2, TeamId = 16, PlayerName = "Gianluca Mancini", CardType = CardType.Yellow, Minute = 34 },
        new MatchCard { Id = 8, MatchId = 2, TeamId = 8,  PlayerName = "Nicolò Barella",   CardType = CardType.Yellow, Minute = 58 },
        new MatchCard { Id = 9, MatchId = 2, TeamId = 16, PlayerName = "Bryan Cristante",  CardType = CardType.Yellow, Minute = 80 },

        // Maç 14 - Inter 2-1 Fiorentina
        new MatchCard { Id = 10, MatchId = 14, TeamId = 5, PlayerName = "Luca Ranieri",       CardType = CardType.Yellow, Minute = 30 },
        new MatchCard { Id = 11, MatchId = 14, TeamId = 8, PlayerName = "Alessandro Bastoni", CardType = CardType.Yellow, Minute = 61 },
        new MatchCard { Id = 12, MatchId = 14, TeamId = 5, PlayerName = "Rolando Mandragora", CardType = CardType.Yellow, Minute = 88 }
        };

        public static readonly Substitution[] Substitutions =
        {
        // Maç 13 - Milan 2-1 Roma
        new Substitution { Id = 1, MatchId = 13, TeamId = 16, PlayerIn = "Lorenzo Pellegrini", PlayerOut = "Stephan El Shaarawy", Minute = 58 },
        new Substitution { Id = 2, MatchId = 13, TeamId = 12, PlayerIn = "Christian Pulisic",  PlayerOut = "Samuel Chukwueze",    Minute = 64 },
        new Substitution { Id = 3, MatchId = 13, TeamId = 12, PlayerIn = "Yunus Musah",        PlayerOut = "Ruben Loftus-Cheek",  Minute = 78 },
        new Substitution { Id = 4, MatchId = 13, TeamId = 16, PlayerIn = "Andrea Belotti",     PlayerOut = "Tammy Abraham",       Minute = 79 },
        new Substitution { Id = 5, MatchId = 13, TeamId = 12, PlayerIn = "Noah Okafor",        PlayerOut = "Rafael Leão",         Minute = 88 },

        // Maç 2 - Roma 1-2 Inter
        new Substitution { Id = 6, MatchId = 2, TeamId = 16, PlayerIn = "Andrea Belotti",       PlayerOut = "Tammy Abraham",       Minute = 62 },
        new Substitution { Id = 7, MatchId = 2, TeamId = 8,  PlayerIn = "Davide Frattesi",      PlayerOut = "Henrikh Mkhitaryan",  Minute = 70 },
        new Substitution { Id = 8, MatchId = 2, TeamId = 8,  PlayerIn = "Marko Arnautović",     PlayerOut = "Marcus Thuram",       Minute = 85 },

        // Maç 14 - Inter 2-1 Fiorentina
        new Substitution { Id = 9,  MatchId = 14, TeamId = 5, PlayerIn = "Lucas Beltrán",   PlayerOut = "Albert Gudmundsson", Minute = 70 },
        new Substitution { Id = 10, MatchId = 14, TeamId = 8, PlayerIn = "Davide Frattesi", PlayerOut = "Nicolò Barella",     Minute = 75 },
        new Substitution { Id = 11, MatchId = 14, TeamId = 8, PlayerIn = "Mehdi Taremi",    PlayerOut = "Marcus Thuram",      Minute = 80 }
        };
    }
}
