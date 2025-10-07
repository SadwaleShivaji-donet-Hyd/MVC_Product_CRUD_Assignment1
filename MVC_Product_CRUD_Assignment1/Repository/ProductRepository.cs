using MVC_Product_CRUD_Assignment1.Models;

namespace MVC_Product_CRUD_Assignment1.Repository
{
    public class ProductRepository : IProductRepository
    {
        static List<Product> products = new List<Product>
            {
            new Product{Id=1,Name="Biscuits",Price=45},
            new  Product{Id=2,Name="Ice Cream",Price=50},
            new Product{Id=3,Name="Orange Juice",Price=35}
    };


        public void AddProduct(Product product)
        {
            products.Add(product);  
        }

        public void DeleteProduct(int id)
        {
           var productDeleted= products.FirstOrDefault(p => p.Id==id);
            if (productDeleted != null)
            {
                products.Remove(productDeleted);
            }
        }

        public IEnumerable<Product> GetAllProducts()
        {
            return products;
        }

        public Product GetProductById(int id)
        {
            var productbyid=products.FirstOrDefault(p => p.Id==id);
           
                return productbyid;
            
        }

        public void UpdateProduct(Product product)
        {
           var updatedproduct=products.FirstOrDefault(p=>p.Id==product.Id);
            if (updatedproduct != null)
            {
                updatedproduct.Price = product.Price;
                updatedproduct.Name = product.Name;

            }
        }
    }
}
