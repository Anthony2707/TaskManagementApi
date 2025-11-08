using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Infrastructure.Data
{
    /// <summary>
    /// Fábrica que permite a EF Core crear el contexto en tiempo de diseño
    /// (para migraciones o actualización de base de datos).
    /// </summary>
    public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();

            // Usa la misma cadena de conexión que definiste en appsettings.json
            optionsBuilder.UseSqlServer(
                "Server=localhost;Database=TaskManagementDB;User Id=sa;Password=12345;TrustServerCertificate=True;"
            );

            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
}
