using Microsoft.AspNetCore.Mvc;
using Mvc_Collection_Crud.Models;
using Mvc_Collection_Crud.Repositories;
using System.Reflection.Metadata.Ecma335;

namespace Mvc_Collection_Crud.Controllers
{
    public class ProductController : Controller
    {
        IProductRepo _MyRepo;
        public ProductController(IProductRepo MyRepo)
        {
            _MyRepo = MyRepo;
        }
        public IActionResult DisplayAll()
        {
            IEnumerable<Product> products=_MyRepo.DisplayAllProducts();
            return View(products);
        }
        [HttpGet]
        public IActionResult DisplayById()
        {
            return View();
        }
        [HttpPost]
        public IActionResult DisplayById(int id)
        {
            Product product = _MyRepo.DisplayProductById(id);
            if (product == null)
            {
                return Content("Product Not Found");
            }
            return View(product);
        }
        [HttpGet]
        public IActionResult AddProduct()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddProduct(Product product)
        {
            _MyRepo.AddNewProduct(product);
            return View(product);
        }
        [HttpGet]
        public IActionResult UpdatePrice()
        {
            return View();
        }
        [HttpPost]
        public IActionResult UpdatePrice(int Id, decimal Price)
        {
            Product product = new Product();
            product.Id = Id;
            product.Name = null;
            product.Price = Price;
            bool found = _MyRepo.UpdateProductPrice(product);
            if (!found)
            {
                return Content("Product Not Found");
            }
            return View(true);
        }
        [HttpGet]
        public IActionResult DeleteProduct()
        {
            return View();
        }
        [HttpPost]
        public IActionResult DeleteProduct(int Id)
        {
            bool found = _MyRepo.DeleteProduct(Id);
            if (!found)
            { return Content("Product Not Found"); }
            return View(true);
        }
        


    }
}
