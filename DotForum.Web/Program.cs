using DotForum.Application.Services;
using DotForum.Domain.Abstractions;
using DotForum.Domain.Entities;
using DotForum.Infrastructure.InMemory;
using DotForum.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddSingleton<IUserStore, InMemoryUserStore>();
builder.Services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
builder.Services.AddSingleton<IAccountService, AccountService>();

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(20);
        options.SlidingExpiration = true;
        options.Cookie.Name = "DotForum.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
    });

builder.Services.AddAuthorization();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var users = scope.ServiceProvider.GetRequiredService<IUserStore>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
    SeedAdmin(users, hasher);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

static void SeedAdmin(IUserStore users, IPasswordHasher hasher)
{
    if (users.FindByUserName("admin") is not null) return;

    var admin = new User
    {
        UserName = "admin",
        Email = "admin@dotforum.local",
        Role = Roles.Admin,
    };
    admin.PasswordHash = hasher.Hash(admin, "Admin123!");
    users.Add(admin);
}