using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Ders_II.Data;
using Ders_II.Models;

var builder = WebApplication.CreateBuilder(args);

// Veritabanı bağlantısı ayarı 
builder.Services.AddDbContext<Ders_IIContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Ders_IIContext") ?? throw new InvalidOperationException("Connection string 'Ders_IIContext' not found.")));

// --- YENİ EKLENEN KISIM (Session Servisi) ---
// Sepet ve Giriş işlemleri için Session özelliğini ekliyoruz
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // 30 dakika işlem yapılmazsa oturum kapanır
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// MVC servislerini ekle
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor(); 
builder.Services.AddSession();
var app = builder.Build();

// Veritabanı başlangıç verilerini (SeedData) yükle
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<Ders_IIContext>();
    context.Database.Migrate();
    context.Database.ExecuteSqlRaw("""
        IF COL_LENGTH('Siparis', 'TeslimatKisi') IS NULL
            ALTER TABLE Siparis ADD TeslimatKisi nvarchar(max) NULL;
        IF COL_LENGTH('Siparis', 'TeslimatTelefonu') IS NULL
            ALTER TABLE Siparis ADD TeslimatTelefonu nvarchar(max) NULL;
        IF OBJECT_ID('Ayar', 'U') IS NULL
        BEGIN
            CREATE TABLE Ayar (
                Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
                MarkaAdi nvarchar(max) NOT NULL,
                KisaAciklama nvarchar(max) NULL,
                Telefon nvarchar(max) NULL,
                Email nvarchar(max) NULL,
                Adres nvarchar(max) NULL,
                CalismaSaatleri nvarchar(max) NULL,
                TeslimatNotu nvarchar(max) NULL,
                InstagramUrl nvarchar(max) NULL,
                TeslimatAktif bit NOT NULL DEFAULT(1),
                HediyeSiparisiAktif bit NOT NULL DEFAULT(1)
            );
        END
        """);
    SeedData.Initialize(services);
}

// HTTP istek boru hattını yapılandır (Middleware)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.MapStaticAssets();
app.UseRouting();

// --- YENİ EKLENEN KISIM (Session Kullanımı) ---
// Uygulamanın Session kullanmasına izin veriyoruz
app.UseSession();

app.UseAuthorization();

// Varsayılan yönlendirme ayarı (Route Ayarı)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();
app.Run();
