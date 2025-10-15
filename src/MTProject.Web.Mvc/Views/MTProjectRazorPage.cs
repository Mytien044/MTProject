using Abp.AspNetCore.Mvc.Views;
using Abp.Runtime.Session;
using Microsoft.AspNetCore.Mvc.Razor.Internal;

namespace MTProject.Web.Views
{
    public abstract class MTProjectRazorPage<TModel> : AbpRazorPage<TModel>
    {
        [RazorInject]
        public IAbpSession AbpSession { get; set; }

        protected MTProjectRazorPage()
        {
            LocalizationSourceName = MTProjectConsts.LocalizationSourceName;
        }
    }
}
