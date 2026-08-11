using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Serilog;
using WebApplication1.Data;
using WebApplication1.Models;

// ============================================================================
//  PROGRAM.CS - PERSONEL YÖNETİM SİSTEMİ (MVC)
// ============================================================================

var builder = WebApplication.CreateBuilder(args);

// --------------------------------------------------------------------------
//  SERILOG - YAPISAL LOGGING
// --------------------------------------------------------------------------
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day, retainedFileCountLimit: 7)
    .CreateLogger();

builder.Host.UseSerilog();

// --------------------------------------------------------------------------
//  MVC SERVİSLERİ
// --------------------------------------------------------------------------
builder.Services.AddControllersWithViews();

// --------------------------------------------------------------------------
//  HTTPCONTEXTACCESSOR - Giriş yapan kullanıcı bilgisine erişim için
// --------------------------------------------------------------------------
builder.Services.AddHttpContextAccessor();

// --------------------------------------------------------------------------
//  ENTITY FRAMEWORK CORE - DBCONTEXT
// --------------------------------------------------------------------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// --------------------------------------------------------------------------
//  COOKIE AUTHENTICATION
// --------------------------------------------------------------------------
// MVC uygulamalarında JWT yerine Cookie Auth kullanılır.
// Kullanıcı giriş yaptığında bir cookie oluşturulur, sonraki isteklerde bu cookie gönderilir.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(24);
        options.SlidingExpiration = true; // Kullanıcı aktifken cookie süresi uzar
    });

builder.Services.AddAuthorization();

// --------------------------------------------------------------------------
//  CORS (Frontend API çağrıları için)
// --------------------------------------------------------------------------
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

// ============================================================================
//  MIDDLEWARE PIPELINE
// ============================================================================
var app = builder.Build();

// Hata yakalama (Development'ta detaylı, Production'da genel hata sayfası)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseCors("AllowAll");

// Auth sırası: önce Authentication (kim olduğunu anla), sonra Authorization (yetkisini kontrol et)
app.UseAuthentication();
app.UseAuthorization();

// ----------------------------------------------------------------------------
//  ROUTE PATTERN: {controller=Home}/{action=Index}/{id?}
//  Örnek: /Employees/Index -> EmployeesController.Index()
//         /Employees/Details/5 -> EmployeesController.Details(5)
//         /Account/Login -> AccountController.Login()
// ----------------------------------------------------------------------------
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// --------------------------------------------------------------------------
//  VERİTABANI OLUŞTUR + SEED DATA
// --------------------------------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        context.Database.EnsureCreated();
        await AppDbContext.SeedAsync(context);
        Log.Information("Veritabanı hazır - seed data eklendi.");
    }
    catch (Exception ex)
    {
        Log.Error(ex, "Veritabanı başlatma hatası.");
    }
}

app.Run();