using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Tiny_tales.Areas.Identity.Data;
using Tiny_tales.Models;
// test commit
var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>();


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


using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var context = services.GetRequiredService<ApplicationDbContext>();
    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

    context.Database.EnsureCreated();


    var demoUserEmail = "demo@tiny.tales";
    var demoUser = await userManager.FindByEmailAsync(demoUserEmail);

    if (demoUser == null)
    {
        demoUser = new ApplicationUser
        {
            UserName = demoUserEmail,
            Email = demoUserEmail,
            DisplayName = "Tiny_teller"
        };

        await userManager.CreateAsync(demoUser, "Demo123!");
    }


    if (!context.BlogPosts.Any(p => p.AuthorId == demoUser.Id))
    {
        var posts = new List<BlogPost>
        {
            new BlogPost
            {
                Title = "Funny Day",
                Content = "Last weekend I spent quality time with friends, which is a polite way of saying nothing went according to plan. We met at 5 PM. Naturally, everyone arrived at 6. Then we ordered food. Naturally, it arrived cold. A perfect day.",
                CreatedAt = DateTime.UtcNow.AddDays(-3),
                AuthorId = demoUser.Id
            },
            new BlogPost
            {
                Title = "Nothing is Funny in Life",
                Content = "Life is not shiny and rainbow hahaha. But sometimes, spilling coffee on your laptop feels like a personal attack from the universe. Stay strong.",
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                AuthorId = demoUser.Id
            },
            new BlogPost
            {
                Title = "A Trip Down Memory Lane",
                Content = "I opened my old school notebook today. Found a note that said: 'I will be rich and famous.' Currently, I am rich in stress and famous among my three houseplants.",
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                AuthorId = demoUser.Id
            }
        };

        context.BlogPosts.AddRange(posts);
        await context.SaveChangesAsync();
    }
}



app.Run();