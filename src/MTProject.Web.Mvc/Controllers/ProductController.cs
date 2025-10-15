using Microsoft.AspNetCore.Mvc;
using MTProject.Web.Controllers; // <- thêm dòng này

namespace MTProject.Web.Mvc.Controllers
{
    public class ProductController : MTProjectControllerBase
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
