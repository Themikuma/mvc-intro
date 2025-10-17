using Microsoft.EntityFrameworkCore;
using MVC.Intro.Data;
using MVC.Intro.Models;
using MVC.Intro.Models.ViewModels;

namespace MVC.Intro.Services
{
    public class OrderService
    {
        private readonly AppDbContext _context;
        private const string ProductIdsSeparator = ";";

        public OrderService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Order>> GetAllAsync()
        {
            return await _context.Orders.ToListAsync();
        }

        public async Task<Order?> GetByIdAsync(int id)
        {
            return await _context.Orders.FindAsync(id);
        }

        public async Task CreateAsync(OrderViewModel order)
        {
            var ids = order.ProductIds
                .Split(ProductIdsSeparator, StringSplitOptions.RemoveEmptyEntries)
                .Select(id => Guid.Parse(id.Trim()))
                .ToList();

            var products = _context.Products.Where(p => ids.Contains(p.Id)).ToList();

            var productEntity = new Order
            {
                CustomerName = order.CustomerName,
                CustomerEmail = order.CustomerEmail,
                Products = products,
                TotalAmount= products.Sum(p => p.Price)
            };
            _context.Orders.Add(productEntity);
            await _context.SaveChangesAsync();
        }

        public List<Order> GetAll()
        {
            return _context.Orders.ToList();
        }
    }
}
