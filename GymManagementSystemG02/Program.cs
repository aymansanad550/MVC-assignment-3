using GymManagementSystemG02.Contexts;
using GymManagementSystemG02.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemG02
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();

            // Use a connection string that actually works on this machine: the configured one,
            // or SQL Server LocalDB (the instance that ships with Visual Studio) as a fallback.
            // ResolveConnectionString also creates the database and applies the migrations.
            var connectionString = ResolveConnectionString(builder.Configuration);

            builder.Services.AddDbContext<GymDbContext>(options =>
            {
                options.UseSqlServer(connectionString);
            });

            builder.Services.AddScoped<IPlanRepository, PlanRepository>();

            var app = builder.Build();

            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Plan}/{action=Index}/{id?}");

            app.Run();
        }

        /// <summary>
        /// Returns the connection string the app should use, and makes sure the database exists.
        /// It tries the connection string from appsettings.json first, then SQL Server LocalDB
        /// (the instance that installs with Visual Studio), and applies the EF Core migrations
        /// with whichever one connects. The chosen connection is printed to the console.
        /// </summary>
        private static string ResolveConnectionString(IConfiguration configuration)
        {
            const string localDbConnection = @"Server=(localdb)\MSSQLLocalDB;Database=GymDb02;Trusted_Connection=True;TrustServerCertificate=True";
            var configuredConnection = configuration.GetConnectionString("DefaultConnection");

            var candidates = new List<(string Label, string Connection)>
            {
                ("the connection string in appsettings.json", configuredConnection ?? string.Empty),
                ("the SQL Server LocalDB fallback", localDbConnection),
            };

            var failures = new List<string>();
            var attempted = new List<string>();

            foreach (var (label, connection) in candidates)
            {
                if (string.IsNullOrWhiteSpace(connection))
                {
                    failures.Add($"{label}: no value set");
                    continue;
                }

                // Do not retry the same string twice (for example when appsettings.json
                // already points at LocalDB and that connection failed).
                if (attempted.Contains(connection))
                {
                    continue;
                }

                attempted.Add(connection);

                try
                {
                    var options = new DbContextOptionsBuilder<GymDbContext>()
                        .UseSqlServer(connection)
                        .Options;

                    using (var db = new GymDbContext(options))
                    {
                        db.Database.Migrate();
                    }

                    Console.WriteLine($"[Startup] Database ready using {label} ({Describe(connection)}).");
                    return connection;
                }
                catch (Exception ex)
                {
                    failures.Add($"{label} ({Describe(connection)}): {ex.Message}");
                }
            }

            Console.WriteLine("[Startup] Could not create or update the database with either connection string.");
            foreach (var failure in failures)
            {
                Console.WriteLine($"[Startup]   {failure}");
            }
            Console.WriteLine("[Startup] Fix ConnectionStrings:DefaultConnection in appsettings.json, or install SQL Server LocalDB. See README.md.");

            return configuredConnection ?? localDbConnection;
        }

        /// <summary>Server and database of a connection string, without any credentials.</summary>
        private static string Describe(string connectionString)
        {
            try
            {
                var parsed = new SqlConnectionStringBuilder(connectionString);
                return $"Server={parsed.DataSource};Database={parsed.InitialCatalog}";
            }
            catch
            {
                return "unreadable connection string";
            }
        }
    }
}
