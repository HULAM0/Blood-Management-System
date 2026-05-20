using BloodManagementSystem.Components;
using BloodManagementSystem.Data;
using BloodManagementSystem.Models;
using BloodManagementSystem.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<AppDbContext>();

// Use our custom login page
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/login";
    options.LogoutPath = "/api/logout";
    options.AccessDeniedPath = "/login";
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddCascadingAuthenticationState();

builder.Services.AddScoped<DonorService>();
builder.Services.AddScoped<HospitalService>();
builder.Services.AddScoped<BloodRequestService>();
builder.Services.AddScoped<DonationService>();
builder.Services.AddScoped<DashboardService>();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var roles = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();
    var users = scope.ServiceProvider
        .GetRequiredService<UserManager<ApplicationUser>>();

    foreach (var role in new[] { "Admin", "Donor", "HospitalStaff" })
        if (!await roles.RoleExistsAsync(role))
            await roles.CreateAsync(new IdentityRole(role));

    if (await users.FindByEmailAsync("admin@blood.com") == null)
    {
        var admin = new ApplicationUser
        {
            UserName = "admin@blood.com",
            Email = "admin@blood.com",
            FullName = "Admin",
            EmailConfirmed = true
        };
        await users.CreateAsync(admin, "Admin@123");
        await users.AddToRoleAsync(admin, "Admin");
    }
}

app.UseExceptionHandler("/Error");
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

// Logout endpoint
app.MapGet("/api/logout", async (SignInManager<ApplicationUser> signIn) =>
{
    await signIn.SignOutAsync();
    return Results.Redirect("/login");
});

// Login POST endpoint
app.MapPost("/api/login", async (HttpContext context, SignInManager<ApplicationUser> signInManager) =>
{
    var email = context.Request.Form["Input.Email"].ToString();
    if (string.IsNullOrEmpty(email))
    {
        email = context.Request.Form["email"].ToString();
    }

    var password = context.Request.Form["Input.Password"].ToString();
    if (string.IsNullOrEmpty(password))
    {
        password = context.Request.Form["password"].ToString();
    }

    var result = await signInManager.PasswordSignInAsync(email, password, false, false);
    if (result.Succeeded)
    {
        return Results.Redirect("/");
    }
    else
    {
        return Results.Redirect("/login?error=Invalid email or password.");
    }
});

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();