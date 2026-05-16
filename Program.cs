using Microsoft.EntityFrameworkCore;
using MyMoviesApp.Data;
using MyMoviesApp.Models;  // ADD THIS LINE

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Register the database context with SQLite
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Map to Movies controller
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Movies}/{action=Index}/{id?}");

// Create database and seed with your favorite movies
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.EnsureCreated();
    
    // Add your favorite movies if the database is empty
    if (!dbContext.Movies.Any())
    {
        dbContext.Movies.AddRange(
            new Movie { Title = "Inception", ReleaseDate = new DateTime(2010, 7, 16), Genre = "Sci-Fi", Price = 12.99m },
            new Movie { Title = "The Dark Knight", ReleaseDate = new DateTime(2008, 7, 18), Genre = "Action", Price = 11.99m },
            new Movie { Title = "Interstellar", ReleaseDate = new DateTime(2014, 11, 7), Genre = "Sci-Fi", Price = 13.99m },
            new Movie { Title = "The Matrix", ReleaseDate = new DateTime(1999, 3, 31), Genre = "Action", Price = 9.99m }
        );
        dbContext.SaveChanges();
    }
}

app.Run();