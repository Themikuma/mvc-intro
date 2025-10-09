using Microsoft.AspNetCore.Mvc;
using MVC.Intro.Models;
using MVC.Intro.Services;

namespace MVC.Intro.Controllers
{
    [Route("[controller]/[action]")]
    public class ProductController : Controller
    {
        ProductService _productService;
        public ProductController(ProductService productService)
        {
            _productService = productService;
        }
        [HttpGet("")]
        public IActionResult Index()
        {
            return View(_productService.GetAllProducts());
        }

        [HttpGet("{id}")]
        public IActionResult Details(Guid id)
        {
            return View(_productService.GetProductById(id));
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            _productService.DeleteProduct(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult CreateProduct(Product product)
        {
            if (!ModelState.IsValid)
            {
                return View("Create", product);
            }
            _productService.AddProduct(product);
            return RedirectToAction(nameof(Index));
        }
    }
}
