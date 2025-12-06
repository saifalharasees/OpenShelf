using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OpenShelf.Data;

var builder = WebApplication.CreateBuilder(args);

// =====================================================================
//  SERVICES
// =====================================================================

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("AppConStr"))
);

// Identity
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// =====================================================================
//  BUILD APP
// =====================================================================

var app = builder.Build();

// =====================================================================
//  MIDDLEWARE
// =====================================================================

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

// =====================================================================
//  ROUTING
// =====================================================================


app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
);




app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

// =====================================================================
//  SEED ROLES — ??? ????: ????? ????? Admin / Librarian / User
// =====================================================================

async Task CreateRolesAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();

    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    string[] roles = new[] { "Admin", "Librarian" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }
}

// ????? ??? Seeding
await CreateRolesAsync(app);

// =====================================================================
//  RUN APP
// =====================================================================

app.Run();
