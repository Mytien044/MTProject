using Abp.AutoMapper;
using Abp.Modules;
using Abp.Reflection.Extensions;
using MTProject.Authorization;

namespace MTProject
{
    [DependsOn(
        typeof(MTProjectCoreModule), 
        typeof(AbpAutoMapperModule))]
    public class MTProjectApplicationModule : AbpModule
    {
        public override void PreInitialize()
        {
            Configuration.Authorization.Providers.Add<MTProjectAuthorizationProvider>();
        }

        public override void Initialize()
        {
            var thisAssembly = typeof(MTProjectApplicationModule).GetAssembly();

            IocManager.RegisterAssemblyByConvention(thisAssembly);

            Configuration.Modules.AbpAutoMapper().Configurators.Add(
                // Scan the assembly for classes which inherit from AutoMapper.Profile
                cfg => cfg.AddMaps(thisAssembly)
            );
        }
    }
}
