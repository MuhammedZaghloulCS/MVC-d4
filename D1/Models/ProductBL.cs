namespace D1.Models
{
    public class ProductBL
    {
        public List<Product> products;

        public ProductBL()
        {
            products = [
                new Product { ID = 1, Name = "Laptop", Description = "High performance laptop", Price = 1200.50m, Image = "account.svg" },
                new Product { ID = 2, Name = "Smartphone", Description = "Latest smartphone with OLED display", Price = 899.99m, Image = "faq.svg" },
                new Product { ID = 3, Name = "Headphones", Description = "Noise cancelling over-ear headphones", Price = 199.99m, Image = "filter.png" },
                new Product { ID = 4, Name = "Smartwatch", Description = "Water resistant smartwatch", Price = 249.99m, Image = "logo2.png" },
                new Product { ID = 5, Name = "Camera", Description = "DSLR camera with 24MP sensor", Price = 599.00m, Image = "logo.png" }

            ];
        }
    
        public List<Product> AllProducts()
        {
            return products;
        }

        public Product? GetProductById(int id)
        {
            return products.FirstOrDefault(e => e.ID == id);
        }
    }
}
