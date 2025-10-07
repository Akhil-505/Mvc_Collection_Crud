using Mvc_Collection_Crud.Models;

namespace Mvc_Collection_Crud.Repositories
{
    public class CollectionRepo:IProductRepo
    {
        public static List<Product> products = new List<Product>
        {
            new Product { Id = 1,Name="Apple",Price=25 },
            new Product{Id=2,Name="Banana",Price=10} 
        };
        public IEnumerable<Product> DisplayAllProducts()
        {
            return products;
        }

        public Product DisplayProductById(int id)
        {
            Product product = products.FirstOrDefault(p => p.Id == id);
            return product;
        }
        public void AddNewProduct(Product product)
        {
            product.Id = products.Max(p => p.Id) + 1 ;
            products.Add(product);
        }
        public bool UpdateProductPrice(Product product)
        {
            Product product1 = DisplayProductById(product.Id);
            if (product1 != null)
            {
                product1.Price = product.Price;
                return true;
            }
            return false;
        }

          public bool DeleteProduct(int id)
            {
                Product product1 = DisplayProductById(id);
                if (product1 != null)
                {
                    products.Remove(product1);
                    return true;
                }
                return false;
            }
        
    }
}
