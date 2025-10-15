using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using MTProject.Configuration;
using MTProject.Web;

namespace MTProject.EntityFrameworkCore
{
    /* This class is needed to run "dotnet ef ..." commands from command line on development. Not used anywhere else */
    public class MTProjectDbContextFactory : IDesignTimeDbContextFactory<MTProjectDbContext>
    {
        public MTProjectDbContext CreateDbContext(string[] args)
        {
            var builder = new DbContextOptionsBuilder<MTProjectDbContext>();

            /*
             You can provide an environmentName parameter to the AppConfigurations.Get method. 
             In this case, AppConfigurations will try to read appsettings.{environmentName}.json.
             Use Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") method or from string[] args to get environment if necessary.
             https://docs.microsoft.com/en-us/ef/core/cli/dbcontext-creation?tabs=dotnet-core-cli#args
             */
            var configuration = AppConfigurations.Get(WebContentDirectoryFinder.CalculateContentRootFolder());

            // ⚙️ Cấu hình kết nối có Timeout = 120 giây (tránh lỗi "Execution Timeout Expired")
            builder.UseSqlServer(
                configuration.GetConnectionString(MTProjectConsts.ConnectionStringName),
                options => options.CommandTimeout(120)
            );

            return new MTProjectDbContext(builder.Options);
        }
    }
}
