using Microsoft.AspNetCore.Mvc;
using Abp.AspNetCore.Mvc.Authorization;
using MTProject.Controllers;

namespace MTProject.Web.Controllers
{
    [AbpMvcAuthorize]
    public class AboutController : MTProjectControllerBase
    {
        public ActionResult Index()
        {
            return View();
        }
	}
}
