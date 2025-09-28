using D1.Models;
using Microsoft.AspNetCore.Mvc;

namespace D1.Controllers
{
    public class ProductController : Controller
    {
        ProductBL ProductBL=new ProductBL();
        public IActionResult Index()
        {
            return View("showAll",ProductBL.AllProducts());
        }
        public IActionResult Details(int id)
        {
            var product = ProductBL.GetProductById(id);

            return product==null? NotFound() : View("ShowProduct", ProductBL.GetProductById(id));
        }


        public IActionResult ProductCard(int id)
        {

            return View("ProductCard", ProductBL.GetProductById(id)); 
        }
    }
}
