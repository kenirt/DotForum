using DotForum.Application;
using DotForum.Domain.Abstractions;
using DotForum.Domain.Entities;
using DotForum.Infrastructure;
using DotForum.Infrastructure.Data;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication().AddInfrastructure(builder.Configuration);

builder.Services.AddControllersWithViews();

builder
    .Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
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
    var seeder = scope.ServiceProvider.GetRequiredService<DbSeeder>();
    await seeder.SeedAsync();

    var users = scope.ServiceProvider.GetRequiredService<IUserStore>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

    SeedAdmin(users, hasher, builder.Configuration);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

static void SeedAdmin(IUserStore users, IPasswordHasher hasher, IConfiguration configuration)
{
    var username = configuration["AdminSeed:Username"];
    var email = configuration["AdminSeed:Email"];
    var password = configuration["AdminSeed:Password"];

    if (
        string.IsNullOrWhiteSpace(username)
        || string.IsNullOrWhiteSpace(email)
        || string.IsNullOrWhiteSpace(password)
    )
    {
        throw new InvalidOperationException("Brak konfiguracji początkowego administratora.");
    }

    if (users.FindByUserName(username) is not null)
        return;

    var admin = new User
    {
        Username = username,
        Email = email,
        Role = Roles.Admin,
    };

    admin.PasswordHash = hasher.Hash(admin, password);
    users.Add(admin);
}
