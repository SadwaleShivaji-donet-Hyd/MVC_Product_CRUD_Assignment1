using Microsoft.AspNetCore.Mvc;
using MVC_Product_CRUD_Assignment1.Models;
using MVC_Product_CRUD_Assignment1.Repository;

namespace MVC_Product_CRUD_Assignment1.Controllers
{
    public class ProductController : Controller
    {//creating the object of Interface
        private readonly IProductRepository _repo;

        //Dependency injection , using the constructor to inject the repository(it can be anything sql database or collection)
        public ProductController(IProductRepository repo)
        {
            _repo = repo;
            
        }
        public IActionResult Index()
        {
            var products= _repo.GetAllProducts();
            return View(products);
        }
        public IActionResult Details(int id)
        {
            var product= _repo.GetProductById(id);

            return View(product);
        }
        public IActionResult Delete(int id) => View(_repo.GetProductById(id));

        [HttpPost, ActionName("DeleteConfirmed")]
        public IActionResult DeleteConfirmed(int id)
        {
            _repo.DeleteProduct(id);
            return RedirectToAction("Index");

        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Product product)
        {
            if (ModelState.IsValid)
            {
                _repo.AddProduct(product);
                return RedirectToAction("Index");
            }
            return View(product);
        }
        public IActionResult Edit(int id)
        {
            var car = _repo.GetProductById(id);
            if (car == null)
            {
                return NoContent();
            }
            return View(car);
        }
        [HttpPost]
        public IActionResult Edit(int id, [Bind("Id,Name,Price")] Product product)
        {
            if (id != product.Id)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                _repo.UpdateProduct(product);
                return RedirectToAction("Index");
            }
            return View(product);
        }

    }
}
