using Microsoft.AspNetCore.Mvc;
using MVC.Intro.Models;
using MVC.Intro.Models.ViewModels;
using MVC.Intro.Services;

namespace MVC.Intro.Controllers
{
    public class OrderController : Controller
    {
        private readonly OrderService _orderService;
        public OrderController(OrderService orderService)
        {
            _orderService = orderService;
        }
        public IActionResult Index()
        {
            var orders = _orderService.GetAll();
            return View(orders);
        }

        public IActionResult Details(int id)
        {
            return View();
        }

        [HttpGet]
        public IActionResult Create(int id)
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(OrderViewModel order)
        {
            _orderService.CreateAsync(order);
            return RedirectToAction(nameof(Index));
        }
    }
}
