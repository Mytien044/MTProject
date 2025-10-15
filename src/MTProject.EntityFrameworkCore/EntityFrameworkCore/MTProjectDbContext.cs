using Abp.Zero.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MTProject.Authorization.Roles;
using MTProject.Authorization.Users;
using MTProject.Entities;
using MTProject.MultiTenancy;

namespace MTProject.EntityFrameworkCore
{
    public class MTProjectDbContext : AbpZeroDbContext<Tenant, Role, User, MTProjectDbContext>
    {
        /* Define a DbSet for each entity of the application */
        public DbSet<Product> Products { get; set; }

        public MTProjectDbContext(DbContextOptions<MTProjectDbContext> options)
            : base(options)
        {
        }
    }
}
