<p align="center">
  <img src="docs/images/banner.jpg" alt="Serie A Lig Platformu" width="100%">
</p>

<h1 align="center">Serie A Lig Platformu</h1>

<p align="center">
  Serie A 2026/27 sezonu için <b>dinamik puan durumu</b>, <b>haftalık fikstür</b>, <b>dakika dakika maç detayı</b><br>
  ve <b>Türkçe yönetim paneli</b> sunan; ASP.NET Core Web API + MVC ile geliştirilmiş iki katmanlı bir web uygulaması.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white" alt=".NET 10">
  <img src="https://img.shields.io/badge/ASP.NET%20Core-Web%20API%20%2B%20MVC-512BD4?logo=dotnet&logoColor=white" alt="ASP.NET Core">
  <img src="https://img.shields.io/badge/EF%20Core-10.0.13-6C3FB5" alt="EF Core 10">
  <img src="https://img.shields.io/badge/SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white" alt="SQL Server">
  <img src="https://img.shields.io/badge/AutoMapper-17.0-BE1E2D" alt="AutoMapper 17">
  <img src="https://img.shields.io/badge/Bootstrap-5-7952B3?logo=bootstrap&logoColor=white" alt="Bootstrap 5">
  <img src="https://img.shields.io/badge/Swagger-UI-85EA2D?logo=swagger&logoColor=black" alt="Swagger UI">
</p>

<p align="center">
  <a href="#-öne-çıkanlar">Öne Çıkanlar</a> •
  <a href="#-ekran-görüntüleri">Ekran Görüntüleri</a> •
  <a href="#-mimari">Mimari</a> •
  <a href="#-api-uç-noktaları">API</a> •
  <a href="#-iş-kuralları">İş Kuralları</a> •
  <a href="#-kurulum">Kurulum</a> •
  <a href="#-demo-verisi">Demo Verisi</a>
</p>

---

## ✨ Öne Çıkanlar

| | |
|---|---|
| 📊 **Dinamik puan durumu** | Ayrı bir tablo tutulmaz; sıralama her istekte yalnızca **biten** maçlardan hesaplanır. Puan → averaj → atılan gol sıralaması, son 5 maç formu, bölge renkleri ve puan dağılımı şeridi. |
| 📅 **Haftalık fikstür** | 13 haftalık sezon, gün gün gruplanmış maç kartları, hafta ilerleme çubuğu, haftanın özeti ve otomatik seçilen "haftanın öne çıkan maçı". |
| ⏱️ **Maç detayı** | Skor tabelası, dakika şeridi, filtrelenebilir zaman çizelgesi, devre skorları, gol / kart / oyuncu değişikliği panelleri ve istatistikler. |
| 🛠️ **Türkçe yönetim paneli** | Sidebar'lı ayrı admin çerçevesi; **maç ve takım** için listeleme, filtreleme, ekleme, düzenleme, silme. İş kuralı hataları formda Türkçe gösterilir. |
| 🛡️ **İki katmanlı doğrulama** | WebUI'de anlık form doğrulaması, API'de veri doğrulaması + veritabanına bakan iş kuralları. Doğru HTTP kodları (200/201/204/400/404/409). |
| 🧱 **Temiz katman ayrımı** | Arayüz veritabanına **hiç erişmez**; bütün veri `HttpClient` ile API'den gelir. |

---

## 📸 Ekran Görüntüleri

### Puan Durumu
Lig lideri, en golcü takım, en az gol yiyen takım ve düşme hattı özet kartları; puan dağılımı şeridinde bir takıma tıklayınca tabloda o satıra gidilir.

<p align="center"><img src="docs/images/01-puan-durumu.png" alt="Puan Durumu" width="90%"></p>

<table>
  <tr>
    <td width="50%"><img src="docs/images/02-puan-tablosu.png" alt="Puan tablosu"></td>
    <td width="50%">
      <b>Genel sıralama</b><br><br>
      • Şampiyonlar Ligi / Avrupa / Düşme hattı filtreleri<br>
      • Takım arama<br>
      • Renkli averaj ve son 5 maç rozetleri (G / B / M)<br>
      • "Formda olanlar": son 5 maçta en çok puan toplayanlar<br>
      • <code>?week=</code> ile geçmiş bir haftanın tablosu
    </td>
  </tr>
</table>

### Haftalık Fikstür

<table>
  <tr>
    <td width="50%"><img src="docs/images/03-fikstur.png" alt="Fikstür - hafta seçici"></td>
    <td width="50%"><img src="docs/images/04-fikstur-maclar.png" alt="Fikstür - haftanın maçları"></td>
  </tr>
  <tr>
    <td align="center"><sub>Hafta seçici: tarih aralıkları, güncel ve aktif hafta</sub></td>
    <td align="center"><sub>Gün gün maç kartları, hafta özeti ve sonuç dağılımı</sub></td>
  </tr>
</table>

### Maç Detayı

<table>
  <tr>
    <td width="50%"><img src="docs/images/05-mac-detayi.png" alt="Maç detayı - skor tabelası"></td>
    <td width="50%"><img src="docs/images/06-mac-olaylari.png" alt="Maç detayı - zaman çizelgesi"></td>
  </tr>
  <tr>
    <td align="center"><sub>Skor tabelası, golcüler ve dakika dakika maç akışı</sub></td>
    <td align="center"><sub>Zaman çizelgesi, devre skorları ve istatistikler</sub></td>
  </tr>
</table>

### Yönetim Paneli

<table>
  <tr>
    <td width="50%"><img src="docs/images/07-admin-maclar.png" alt="Admin - Maç Yönetimi"></td>
    <td width="50%"><img src="docs/images/08-admin-mac-formu.png" alt="Admin - Maç formu"></td>
  </tr>
  <tr>
    <td align="center"><sub>Maç Yönetimi: takım / hafta / durum filtreleri</sub></td>
    <td align="center"><sub>Maç ekle / düzenle: skor alanları duruma göre açılır, stadyum otomatik dolar</sub></td>
  </tr>
  <tr>
    <td width="50%"><img src="docs/images/09-admin-is-kurali.png" alt="Admin - İş kuralı hatası"></td>
    <td width="50%"><img src="docs/images/10-admin-takimlar.png" alt="Admin - Takım Yönetimi"></td>
  </tr>
  <tr>
    <td align="center"><sub>API'nin iş kuralı hatası formda Türkçe gösterilir</sub></td>
    <td align="center"><sub>Takım Yönetimi: lig özeti, arama ve CRUD</sub></td>
  </tr>
  <tr>
    <td width="50%"><img src="docs/images/11-admin-takim-formu.png" alt="Admin - Takım formu"></td>
    <td width="50%"><img src="docs/images/12-swagger.png" alt="Swagger UI"></td>
  </tr>
  <tr>
    <td align="center"><sub>Takım formu: canlı rozet önizlemesi ve kulüp renkleri</sub></td>
    <td align="center"><sub>API dokümantasyonu (Swagger UI)</sub></td>
  </tr>
</table>

---

## 🏗️ Mimari

Çözüm iki projeden oluşur. **Arayüz veritabanını tanımaz**; yalnızca API ile JSON üzerinden konuşur.

```mermaid
flowchart LR
    U([Kullanıcı / Yönetici]) --> W

    subgraph W[SerieA.WebUI · ASP.NET Core MVC]
        C1[Controllers] --> V[Razor Views + Partial'lar]
        C1 --> VM[ViewModels]
    end

    W -- "HttpClient (JSON)" --> A

    subgraph A[SerieA.API · ASP.NET Core Web API]
        C2[Controllers] --> M[AutoMapper<br>Entity ⇄ DTO]
        C2 --> X[SerieADbContext]
    end

    X -- "EF Core" --> DB[(SQL Server<br>SerieADb)]
```

| Katman | Sorumluluk |
|---|---|
| **SerieA.API** | Veritabanı erişimi (EF Core), DTO dönüşümü (AutoMapper), doğrulama, iş kuralları, puan durumu hesabı, HTTP durum kodları |
| **SerieA.WebUI** | Sayfaların çizimi (Razor + partial), form doğrulaması, API hatalarının kullanıcıya Türkçe gösterilmesi, hata sayfası |

### Proje yapısı

```text
SerieA/
├── SerieA.slnx
├── SerieA.API/                     # ASP.NET Core Web API
│   ├── Controllers/                # Teams, Matches, MatchGoals, MatchCards, Substitutions, Standings
│   ├── Entities/                   # Team, Match, MatchGoal, MatchCard, Substitution, MatchStatus, CardType
│   ├── Context/                    # SerieADbContext + SeedData (HasData)
│   ├── DTOs/                       # Result / Create / Update DTO'ları (varlık başına klasör)
│   ├── Mappings/                   # AutoMapper MappingProfile
│   ├── Migrations/                 # InitialCreate, SeedTeams, SeedMatches, SeedMatchEvents
│   └── Scripts/                    # SerieA_DemoVeri.sql (1-10. hafta + maç olayları)
└── SerieA.WebUI/                   # ASP.NET Core MVC
    ├── Controllers/                # Standings, Fixtures, Match, Admin, Home (hata sayfası)
    ├── ViewModels/                 # API cevaplarının karşılıkları + sayfa / form modelleri
    ├── Views/
    │   ├── Standings/              # _StandingsHero, _PointsLadder, _SummaryCards, _StandingsTable, _StandingsRow, _StandingsSidebar
    │   ├── Fixtures/               # _FixturesHero, _WeekSelector, _WeekInfo, _FixtureCard, _WeeklySummary, _FeaturedMatch
    │   ├── Match/                  # _MatchHero, _MatchFlowStrip, _MatchTimeline, _TimelineEvent, paneller…
    │   ├── Admin/                  # Teams, Matches, tablolar, satırlar, form ve silme pencereleri
    │   └── Shared/                 # _Layout (koyu tema), _AdminLayout (açık tema), _AdminSidebar, _AdminTopbar, Error
    └── wwwroot/                    # site.css, standings.css, fixtures.css, match-detail.css, admin.css, *.js
```

### Veri modeli

```mermaid
erDiagram
    TEAM ||--o{ MATCH : "ev sahibi"
    TEAM ||--o{ MATCH : "deplasman"
    MATCH ||--o{ MATCH_GOAL : içerir
    MATCH ||--o{ MATCH_CARD : içerir
    MATCH ||--o{ SUBSTITUTION : içerir

    TEAM {
        int Id PK
        string Name
        string ShortName
        string City
        string Stadium
        string LogoUrl
        string PrimaryColor
        string SecondaryColor
    }
    MATCH {
        int Id PK
        int HomeTeamId FK
        int AwayTeamId FK
        int Week
        datetime MatchDate
        int HomeScore
        int AwayScore
        int Status "NotStarted, Live, Finished, Postponed"
        string Stadium
    }
    MATCH_GOAL {
        int Id PK
        int MatchId FK
        int TeamId FK
        string PlayerName
        string AssistPlayerName
        int Minute
        int ExtraMinute
    }
    MATCH_CARD {
        int Id PK
        int MatchId FK
        int TeamId FK
        string PlayerName
        int CardType "Yellow, Red"
        int Minute
        int ExtraMinute
    }
    SUBSTITUTION {
        int Id PK
        int MatchId FK
        int TeamId FK
        string PlayerIn
        string PlayerOut
        int Minute
        int ExtraMinute
    }
```

- Oyuncu tablosu yoktur; oyuncu adları metin olarak tutulur.
- Puan durumu için **tablo yoktur**; `GET /api/standings` her istekte hesaplar.
- Takım silme `Restrict` (maçı olan takım silinemez), maç silme `Cascade` (maçın olayları da silinir).

---

## 🔌 API Uç Noktaları

Temel adres: `https://localhost:7101` · Dokümantasyon: **`/swagger`**

| Kaynak | Uç noktalar | Notlar |
|---|---|---|
| **Takımlar** | `GET /api/teams` · `GET /api/teams/{id}` · `POST` · `PUT /{id}` · `DELETE /{id}` | Aynı isimde takım → **409**; maçı olan takım silinemez → **409** |
| **Maçlar** | `GET /api/matches?week=&status=&team=` · `GET /api/matches/week/{week}` · `GET /api/matches/{id}` · `POST` · `PUT /{id}` · `DELETE /{id}` | `{id}` detayı goller, kartlar ve değişikliklerle döner; hafta 1–38 dışı → **400** |
| **Goller** | `GET /api/matchgoals?matchId=` · `GET /{id}` · `POST` · `PUT /{id}` · `DELETE /{id}` | |
| **Kartlar** | `GET /api/matchcards?matchId=` · `GET /{id}` · `POST` · `PUT /{id}` · `DELETE /{id}` | |
| **Oyuncu değişiklikleri** | `GET /api/substitutions?matchId=` · `GET /{id}` · `POST` · `PUT /{id}` · `DELETE /{id}` | |
| **Puan durumu** | `GET /api/standings?week=` | `week` verilirse o haftanın sonundaki tablo |

**HTTP durum kodları:** `200` okuma · `201` oluşturma (`CreatedAtAction`) · `204` güncelleme / silme · `400` doğrulama ve iş kuralı · `404` bulunamayan kayıt · `409` çakışma.

<details>
<summary>Örnek: bir maçın detayı</summary>

```http
GET /api/matches/13
```

```json
{
  "id": 13,
  "week": 12,
  "matchDate": "2026-11-07T20:45:00",
  "status": "Finished",
  "homeTeamName": "Milan",
  "awayTeamName": "Roma",
  "homeScore": 2,
  "awayScore": 1,
  "stadium": "San Siro",
  "goals": [
    { "teamName": "Milan", "playerName": "Rafael Leão", "assistPlayerName": "Theo Hernández", "minute": 14, "extraMinute": null }
  ],
  "cards": [ "…" ],
  "substitutions": [ "…" ]
}
```
</details>

---

## 📏 İş Kuralları

### Puan durumu
- Galibiyet **3**, beraberlik **1**, mağlubiyet **0** puan.
- Sıralama: **Puan → Averaj → Atılan gol → Takım adı**.
- Averaj = Atılan gol − Yenilen gol.
- Yalnızca **"Maç bitti"** durumundaki maçlar hesaba katılır (canlı, başlamamış ve ertelenen maçlar sayılmaz).

### Maçlar
- Ev sahibi ve deplasman takımı aynı olamaz.
- Bir takım aynı haftada birden fazla maç yapamaz.
- **Canlı / Maç bitti** durumunda iki skor da zorunludur; **Başlamadı / Ertelendi** durumunda skor girilemez.
- Stadyum boş bırakılırsa ev sahibinin stadyumu yazılır.

### Maç olayları
- Her olay geçerli bir maça ve o maçtaki takımlardan birine bağlı olmalıdır.
- Gol yalnızca canlı veya bitmiş maça eklenebilir; bir takımın gol kaydı skorunu aşamaz; asist yapan, golü atan oyuncu olamaz.
- Uzatma dakikası yalnızca 45' ve 90' için geçerlidir (45+2, 90+3).
- Kart: oyuncu başına en fazla 1 kırmızı ve 2 sarı; kırmızı karttan sonra kart verilemez.
- Oyuncu değişikliği: takım başına en fazla 5; giren ve çıkan aynı olamaz; oyundan çıkan oyuncu tekrar giremez.

---

## 🚀 Kurulum

### Gereksinimler
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB, Express veya Developer) ve isteğe bağlı SQL Server Management Studio
- Visual Studio 2026 (ya da `dotnet` CLI)

### 1. Projeyi klonla
```bash
git clone https://github.com/Cihaansaahin/MyAcademy_SerieAProject.git
cd MyAcademy_SerieAProject
```

### 2. Bağlantı adresini kontrol et
`SerieA.API/appsettings.json`:
```json
"ConnectionStrings": {
  "SerieADb": "Server=.;Database=SerieADb;Trusted_Connection=True;TrustServerCertificate=True"
}
```
> LocalDB kullanıyorsan `Server=(localdb)\\MSSQLLocalDB` yaz.

### 3. (İsteğe bağlı) AutoMapper lisans anahtarı
Anahtar kaynak koda yazılmaz; **User Secrets** içinde tutulur:
```bash
dotnet user-secrets init --project SerieA.API
dotnet user-secrets set "AutoMapper:LicenseKey" "<anahtar>" --project SerieA.API
```
Visual Studio'da: **SerieA.API → sağ tık → Manage User Secrets**.

### 4. Veritabanını oluştur
Package Manager Console:
```powershell
Update-Database -Project SerieA.API -StartupProject SerieA.API
```
ya da CLI:
```bash
dotnet ef database update --project SerieA.API
```
Bu adım tabloları kurar ve **seed verisini** yükler: 20 takım, 11–13. haftalar (30 maç), 3 detaylı maç.

### 5. Sezonun tamamını yükle (önerilir)
SSMS'te `SerieA.API/Scripts/SerieA_DemoVeri.sql` dosyasını açıp çalıştır (**F5**).
1–10. haftaları (100 maç) ve biten bütün maçların gol / kart / değişiklik kayıtlarını ekler. Tek bir transaction içinde çalışır ve ikinci kez çalıştırılırsa hiçbir şey eklemeden durur.

### 6. Çalıştır
Visual Studio'da **Solution → Configure Startup Projects → Multiple startup projects** → `SerieA.API` ve `SerieA.WebUI` → **Start**, ardından **Ctrl+F5**.

| Uygulama | Adres |
|---|---|
| WebUI | https://localhost:7015 |
| API | https://localhost:7101 |
| Swagger | https://localhost:7101/swagger |

> WebUI'nin API adresi `SerieA.WebUI/appsettings.json` → `ApiSettings:BaseUrl` ile değiştirilebilir. API kapalıyken WebUI, kırmızı bir hata sayfası yerine Türkçe **"Veri sunucusuna ulaşılamıyor"** sayfası gösterir.

---

## 🗂️ Demo Verisi

| Kaynak | İçerik |
|---|---|
| **Seed + migration** (`Context/SeedData.cs`) | 20 takım · 11–13. haftalar (30 maç) · 3 detaylı maç (Roma–Inter, Milan–Roma, Inter–Fiorentina) |
| **SQL script** (`Scripts/SerieA_DemoVeri.sql`) | 1–10. haftalar (100 maç) · biten bütün maçlar için skorla birebir tutarlı gol, kart ve oyuncu değişikliği kayıtları |

**Toplam:** 13 hafta · 130 maç · 119 biten maç · 12. haftada 1 ertelenen maç (Lecce–Monza) · 13. hafta oynanmamış.

Demo verisi bütün iş kurallarına uyar: her takım haftada tek maç yapar, gol sayıları skorla birebir tutar, oyundan çıkan ya da kırmızı kart gören oyuncu sonrasında olay üretmez. Oyuncu adları demo amaçlıdır; gerçek sezonla birebir aynı olması amaçlanmamıştır.

---

## 🧰 Kullanılan Teknolojiler

| Alan | Teknoloji |
|---|---|
| Çatı | .NET 10, ASP.NET Core Web API, ASP.NET Core MVC (Razor) |
| Veri | Entity Framework Core 10 (SQL Server), Code-First migration, `HasData` seed |
| Eşleme | AutoMapper 17 (`ProjectTo`, `MemberList.Source`, `AssertConfigurationIsValid`) |
| API dokümantasyonu | Microsoft.AspNetCore.OpenApi + Swashbuckle Swagger UI |
| Arayüz | Bootstrap 5, Barlow / Barlow Condensed, saf CSS + az miktarda vanilla JS |
| Doğrulama | DataAnnotations (WebUI + API), `[ApiController]` otomatik 400, iş kuralı kontrolleri |
| Güvenlik | AntiForgery token (CSRF), User Secrets |

---

<p align="center">
  <sub>Bootcamp case projesi · Serie A 2026/27 · Sayfadaki veriler demo amaçlıdır.</sub>
</p>
