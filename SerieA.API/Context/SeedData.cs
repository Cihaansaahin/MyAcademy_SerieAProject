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
    }
}
