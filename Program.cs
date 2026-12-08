using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using RandevuSistemi.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// Şimdilik SQLite kullanıyoruz: kurulum gerektirmiyor, dosya tabanlı,
// hızlı başlamak için ideal. İleride (gerçek müşteri/canlıya çıkınca)
// PostgreSQL ya da SQL Server'a geçmek tek satır değişiklik.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")
        ?? "Data Source=randevu.db"));

// Klinik girişi için çerez (cookie) tabanlı kimlik doğrulama.
// ASP.NET Core Identity'nin tam/ağır altyapısını kullanmıyoruz - kendi
// basit Klinik tablomuz zaten var, ona uygun hafif bir çözüm bu.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Klinik/Giris";
        options.AccessDeniedPath = "/Klinik/Giris";
        options.ExpireTimeSpan = TimeSpan.FromDays(14);
        options.SlidingExpiration = true;
    });
builder.Services.AddAuthorization();

var app = builder.Build();

// Uygulama her açıldığında veritabanını (yoksa) otomatik oluştur.
// Gerçek migration'lara geçmeden önceki en basit yol.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// Randevu alma sayfası, klinik müşterilerinin KENDİ web sitelerine
// widget (iframe) olarak gömülecek. Tarayıcılar varsayılan olarak
// sayfaların başka sitelerde iframe'de gösterilmesini engelleyebiliyor
// (clickjacking koruması); bu sayfa için bilerek izin veriyoruz.
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/Randevu"))
    {
        context.Response.OnStarting(() =>
        {
            context.Response.Headers.Remove("X-Frame-Options");
            context.Response.Headers["Content-Security-Policy"] = "frame-ancestors *";
            return Task.CompletedTask;
        });
    }
    await next();
});

app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();

app.Run();
