using MVC.Intro.Data;
using MVC.Intro.Models;

namespace MVC.Intro.Services
{
    public class ProductService
    {
        private const string ProductPrefix = "PRD_";
        private readonly ILogger<ProductService> _logger;
        private readonly AppDbContext _context;


        public ProductService(ILogger<ProductService> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }
        public List<Product> GetAllProducts()
        {
            return _context.Products.ToList();
        }
        public Product GetProductById(Guid id)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                throw new ArgumentNullException("Product not found");
            }
            return product;
        }

        public Product AddProduct(Product product)
        {
            var toAdd = new Product
            {
                Name = product.Name,
                Price = product.Price
            };
            _logger.LogInformation("Adding product: {ProductName} with price {ProductPrice}", toAdd.Name, toAdd.Price);
            if (product == null)
            {
                throw new ArgumentNullException("Product is null");
            }
            toAdd.Id = Guid.NewGuid();
            if (!toAdd.Name.StartsWith(ProductPrefix))
            {
                DecorateProductName(toAdd);
            }
            _context.Products.Add(toAdd);
            _context.SaveChanges();
            return toAdd;
        }
        public void DeleteProduct(Guid id)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                throw new ArgumentNullException("Product not found");
            }
            _context.Products.Remove(product);
            _context.SaveChanges();
        }

        public Product EditProduct(Product editedProduct)
        {
            var productInDB = _context.Products.FirstOrDefault(p => p.Id == editedProduct.Id);
            if (productInDB == null)
            {
                throw new ArgumentNullException("Product not found in the database");
            }
            if (!editedProduct.Name.StartsWith(ProductPrefix))
            {
                DecorateProductName(editedProduct);
            }
            productInDB.Name = editedProduct.Name;
            productInDB.Price = editedProduct.Price;
            _context.SaveChanges();
            return editedProduct;
        }

        private void DecorateProductName(Product product)
        {
            product.Name = ProductPrefix + product.Name;
        }

    }
}
