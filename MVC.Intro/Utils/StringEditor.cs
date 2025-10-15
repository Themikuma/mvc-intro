using MVC.Intro.Models;

namespace MVC.Intro.Utils
{
    public static class StringEditor
    {
        //Remove the PRO_ prefix when editing or other for better UX (the underscore is forbidden in Name input fiels)
        public static Product UnDecorateProductName(Product product)
        {
            return new Product
            {
                Id = product.Id,
                Name = product.Name.Substring(4),
                Price = product.Price
            };
        }
    }
}
