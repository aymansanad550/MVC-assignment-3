using GymManagementSystemG02.Contexts;
using GymManagementSystemG02.Repositories;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemG02
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<GymDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            builder.Services.AddScoped<IPlanRepository, PlanRepository>();

            var app = builder.Build();

            // Create the database and apply the EF Core migrations at startup, so a fresh
            // clone only needs a valid connection string (see README.md).
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<GymDbContext>();
                var startupLogger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
                try
                {
                    db.Database.Migrate();
                }
                catch (Exception ex)
                {
                    startupLogger.LogError(ex, "Could not create or update the database. Check ConnectionStrings:DefaultConnection in appsettings.json (see README.md).");
                }
            }

            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Plan}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
