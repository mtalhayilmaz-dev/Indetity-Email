
using Microsoft.AspNetCore.Identity;
using MYAcademy_IdentityEmail.Context;
using MYAcademy_IdentityEmail.Entities;

var builder = WebApplication.CreateBuilder(args);

// Veritabanı bağlantısı
builder.Services.AddDbContext<EmailContext>();

// Identity ayarları
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
    // Şifre kuralları

    // Şifrenin minimum uzunluğu
    options.Password.RequiredLength = 8;

    // En az bir küçük harf
    options.Password.RequireLowercase = true;

    // En az bir büyük harf
    options.Password.RequireUppercase = true;

    // En az bir rakam
    options.Password.RequireDigit = true;

    // En az bir özel karakter
    options.Password.RequireNonAlphanumeric = true;


    // Hesap kilitleme ayarları

    // Maksimum başarısız giriş denemesi
    options.Lockout.MaxFailedAccessAttempts = 5;

    // Kilitlenme süresi
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(2);

    // Yeni kullanıcılar için kilitleme aktif
    options.Lockout.AllowedForNewUsers = true;

})
.AddEntityFrameworkStores<EmailContext>()
.AddDefaultTokenProviders();


// MVC servisleri
builder.Services.AddControllersWithViews();

var app = builder.Build();


// HTTP istek ayarları
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStatusCodePagesWithReExecute(
    "/ErrorPages/Page{0}",
    "?statusCode={0}");

app.UseRouting();


// Kimlik doğrulama ve yetkilendirme
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
