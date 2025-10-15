using System.Data.Common;
using Microsoft.EntityFrameworkCore;

namespace MTProject.EntityFrameworkCore
{
    public static class MTProjectDbContextConfigurer
    {
        public static void Configure(DbContextOptionsBuilder<MTProjectDbContext> builder, string connectionString)
        {
            builder.UseSqlServer(connectionString);
        }

        public static void Configure(DbContextOptionsBuilder<MTProjectDbContext> builder, DbConnection connection)
        {
            builder.UseSqlServer(connection);
        }
    }
}
