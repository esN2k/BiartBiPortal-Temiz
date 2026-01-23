using BiartBiPortal.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// dbcontext sqlite
builder.Services.AddDbContext<VeritabaniContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// identity rol yetki
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
    {
        options.Password.RequireDigit = true;
        options.Password.RequiredLength = 6;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<VeritabaniContext>();

// mvc
builder.Services.AddControllersWithViews();

var app = builder.Build();

// hata sayfasi
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Anasayfa/Hata");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// varsayilan route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Anasayfa}/{action=Index}/{id?}");

// identity razor pages
app.MapRazorPages();

app.Run();
