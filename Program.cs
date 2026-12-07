using IntercityCarRental.Data;
using IntercityCarRental.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// DB (MySQL)
builder.Services.AddDbContext<AppDbContext>(options =>
{
    var cs = builder.Configuration.GetConnectionString("DefaultConnection");
    if (string.IsNullOrWhiteSpace(cs))
        throw new InvalidOperationException("Set ConnectionStrings__DefaultConnection before starting the application.");
    options.UseMySql(cs, ServerVersion.AutoDetect(cs));
});

// Identity c ApplicationUser
builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(opt =>
    {
        opt.Password.RequiredLength = 6;
        opt.Password.RequireUppercase = false;
        opt.Password.RequireNonAlphanumeric = false;
        opt.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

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
app.MapRazorPages();

// Apply migrations and optionally bootstrap an administrator.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();

    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    if (!await roleManager.RoleExistsAsync("Admin"))
        await roleManager.CreateAsync(new IdentityRole("Admin"));

    var email = "admin@site.kz";
    var admin = await userManager.FindByEmailAsync(email);
    var bootstrapPassword = builder.Configuration["BootstrapAdmin:Password"];
    if (admin == null && !string.IsNullOrWhiteSpace(bootstrapPassword))
    {
        admin = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FirstName = "Admin",
            LastName = "User",
            EmailConfirmed = true
        };
        var created = await userManager.CreateAsync(admin, bootstrapPassword);
        if (!created.Succeeded)
            throw new InvalidOperationException("Could not create the configured bootstrap administrator.");

        var assigned = await userManager.AddToRoleAsync(admin, "Admin");
        if (!assigned.Succeeded)
            throw new InvalidOperationException("Could not assign the Admin role.");
    }
}

app.Run();
