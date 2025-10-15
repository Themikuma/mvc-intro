using Microsoft.AspNetCore.Mvc;
using MVC.Intro.Models;
using MVC.Intro.Services;
using MVC.Intro.Utils;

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

        public IActionResult Index()
        {
            return View(_productService.GetAllProducts());
        }
        [HttpGet("{id}")]//https://localhost:7206/Product/Details/52e9ba06-3b56-4f3d-973c-388efb0e4417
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

        //GET Product/Edit/{id}
        [HttpGet]
        public IActionResult Edit(Guid id)
        {
            var productInDB = _productService.GetProductById(id);
            if (productInDB == null)
            {
                //This error must be catched
                throw new NullReferenceException("Product not found");
            }

            return View(StringEditor.UnDecorateProductName(productInDB));
        }

        //POST Product/Edit/{id}
        [HttpPost]
        public IActionResult EditProduct(Guid id, Product product)
        {
            Console.WriteLine(id);
            if (!ModelState.IsValid)
            {
                return View("Edit", product);
            }
            _productService.EditProduct(product);
            return RedirectToAction(nameof(Details), new { id = id });
        }
    }
}
