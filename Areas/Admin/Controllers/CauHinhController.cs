using Microsoft.AspNetCore.Mvc;

namespace DACN.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CauHinhController : AdminControllerBase
    {
        public async Task<IActionResult> Index()
        {
            if (!await PrepareAdminLayoutAsync())
            {
                return RedirectToAdminLogin("/Admin/Dashboard");
            }

            return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
        }
    }
}
