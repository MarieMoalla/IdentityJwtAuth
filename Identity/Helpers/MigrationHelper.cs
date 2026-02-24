using Identity.Database;
using Microsoft.EntityFrameworkCore;

namespace Identity.Helpers
{
    public static class MigrationHelper
    {
        public static void RunMigrations(this IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            dbContext.Database.Migrate();
        }
    }
}
