using Portfolio.Services;
using Portfolio.Repositories;
using Microsoft.EntityFrameworkCore;
using Portfolio.Data;

var builder = WebApplication.CreateBuilder(args);

// Register MVC
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient();
builder.Services.AddHttpClient<SupabaseStorageService>();
builder.Services.AddScoped<ICourseRepository, CourseRepository>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
// Register PostgreSQL database
builder.Services.AddDbContext<PortfolioDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("Portfolio"),
        npgsql => npgsql.MigrationsHistoryTable(
            "__EFMigrationsHistory", "portfolio")
    )
);

var app = builder.Build();

// Configure HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<PortfolioDbContext>();

    try
    {
        var connected = await db.Database.CanConnectAsync();

        Console.WriteLine(
            connected
                ? "SUCCESS: Connected to Supabase PostgreSQL!"
                : "FAILED: Could not connect to Supabase."
        );
    }
    catch (Exception ex)
    {
        Console.WriteLine("DATABASE ERROR: " + ex.Message);
    }
}
app.Run();
