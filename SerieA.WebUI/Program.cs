var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// API'ye bağlanacak HttpClient: adresi appsettings.json'dan okur
var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"]
    ?? throw new InvalidOperationException("'ApiSettings:BaseUrl' bulunamadı.");
builder.Services.AddHttpClient("SerieAApi", client => client.BaseAddress = new Uri(apiBaseUrl));

var app = builder.Build();
// Hata sayfası:API kapalıysa anlaşılır mesaj
app.UseExceptionHandler("/Home/Error");

// 404 gibi içeriksiz hata kodlarında da aynı sayfa gösterilsin
app.UseStatusCodePagesWithReExecute("/Home/Error", "?code={0}");

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Standings}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
