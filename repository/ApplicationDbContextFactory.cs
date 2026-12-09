using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using repository;

namespace PetAdoptionCenter.Repository
{
    /// <summary>
    /// Design-time factory used by `dotnet ef`. Reads the connection string from the
    /// ConnectionStrings__DefaultConnection environment variable and falls back to LocalDB.
    /// </summary>
    public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        private const string LocalDbFallback =
            "Server=(localdb)\\mssqllocaldb;Database=PetAdoptionCenter;Trusted_Connection=True;MultipleActiveResultSets=true";

        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var connectionString =
                Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection") ?? LocalDbFallback;

            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            optionsBuilder.UseSqlServer(connectionString);
            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
}
