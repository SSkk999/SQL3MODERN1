using SPR421_Shop.Models;

namespace SPR421_Shop.Repositories.Products
{
    public interface IProductRepository
    {
        IQueryable<Product> Products { get; }
        void Create(Product model);
        void Update(Product model);
        void Delete(Product model);
        Product? GetById(int id);
        IQueryable<Product> GetByCategory(string name);
        IQueryable<Product> GetByPrice(double start, double end);

        bool IsExists(string name);
    }
}
