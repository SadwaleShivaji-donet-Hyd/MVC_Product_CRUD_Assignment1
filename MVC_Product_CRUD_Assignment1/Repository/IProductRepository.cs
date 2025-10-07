using MVC_Product_CRUD_Assignment1.Models;

namespace MVC_Product_CRUD_Assignment1.Repository
{
    public interface IProductRepository
    {
        
        public IEnumerable<Product> GetAllProducts();
        public Product GetProductById(int id);
        public void AddProduct(Product product);    
        public void UpdateProduct(Product product);
        public void DeleteProduct(int id);
    }
}
