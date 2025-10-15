using Abp.AspNetCore.Mvc.ViewComponents;

namespace MTProject.Web.Views
{
    public abstract class MTProjectViewComponent : AbpViewComponent
    {
        protected MTProjectViewComponent()
        {
            LocalizationSourceName = MTProjectConsts.LocalizationSourceName;
        }
    }
}
