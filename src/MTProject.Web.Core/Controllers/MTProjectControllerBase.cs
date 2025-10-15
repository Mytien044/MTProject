using Abp.AspNetCore.Mvc.Controllers;
using Abp.IdentityFramework;
using Microsoft.AspNetCore.Identity;

namespace MTProject.Web.Controllers
{
    public abstract class MTProjectControllerBase : AbpController
    {
        protected MTProjectControllerBase()
        {
            LocalizationSourceName = MTProjectConsts.LocalizationSourceName;
        }

        protected void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}
