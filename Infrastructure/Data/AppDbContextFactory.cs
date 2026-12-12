using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Infrastructure.Data;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>();

        options.UseSqlServer(
            "Initial Catalog=PriceList; Integrated Security=True; TrustServerCertificate=True;"
        );

        return new AppDbContext(options.Options);
    }
}
