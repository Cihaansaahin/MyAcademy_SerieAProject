namespace SerieA.API.Entities;

// Bir maçın olabileceği 4 durum. Veritabanında sayı (0-3) olarak saklanır.
public enum MatchStatus
{
    NotStarted = 0, // Başlamadı
    Live = 1,       // Canlı
    Finished = 2,   // Tamamlandı (puan durumu sadece bunları sayar)
    Postponed = 3   // Ertelendi
}
