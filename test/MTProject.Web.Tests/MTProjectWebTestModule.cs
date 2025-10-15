using Abp.AspNetCore;
using Abp.AspNetCore.TestBase;
using Abp.Modules;
using Abp.Reflection.Extensions;
using MTProject.EntityFrameworkCore;
using MTProject.Web.Startup;
using Microsoft.AspNetCore.Mvc.ApplicationParts;

namespace MTProject.Web.Tests
{
    [DependsOn(
        typeof(MTProjectWebMvcModule),
        typeof(AbpAspNetCoreTestBaseModule)
    )]
    public class MTProjectWebTestModule : AbpModule
    {
        public MTProjectWebTestModule(MTProjectEntityFrameworkModule abpProjectNameEntityFrameworkModule)
        {
            abpProjectNameEntityFrameworkModule.SkipDbContextRegistration = true;
        } 
        
        public override void PreInitialize()
        {
            Configuration.UnitOfWork.IsTransactional = false; //EF Core InMemory DB does not support transactions.
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(MTProjectWebTestModule).GetAssembly());
        }
        
        public override void PostInitialize()
        {
            IocManager.Resolve<ApplicationPartManager>()
                .AddApplicationPartsIfNotAddedBefore(typeof(MTProjectWebMvcModule).Assembly);
        }
    }
}