using Mvc_Collection_Crud.Models;

namespace Mvc_Collection_Crud.Repositories
{
    public interface IProductRepo
    {
        IEnumerable<Product> DisplayAllProducts();
        Product DisplayProductById(int id);
        void AddNewProduct(Product product);
        bool UpdateProductPrice(Product product);
        bool DeleteProduct(int id);

    }
}
