using Microsoft.AspNetCore.Mvc;

namespace SoftUniMVCIntro.Controllers
{
    public class ProductsController : Controller
    {
        public IActionResult Index()
        {
            return this.View();
        }

        [Route("{controller}/{id}")]
        public IActionResult Details(int id)
        {
            string resultMessage =
                id > 0 ? $"Prdocut Details: {id}" : "Invalid Product Id";
            
            return this.Ok(resultMessage);
        }
    }
}
