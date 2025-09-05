using Microsoft.EntityFrameworkCore;
using SPR421_Shop.Models;
using System.Security.Cryptography.Xml;
using System.Xml.Linq;
using static Azure.Core.HttpHeader;

namespace SPR421_Shop.Repositories.Products
{
    public class ProductRepository : IProductRepository
    {

        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }
        public IQueryable<Product> Products => _context.Products;

        public void Create(Product model)
        {
            _context.Products.Add(model);
            _context.SaveChanges();
        }

        public void Delete(Product model)
        {
            _context.Products.Remove(model);
            _context.SaveChanges();
        }

        public IQueryable<Product> GetByCategory(string name)
        {
            IQueryable<Product> retrurn1 = _context.Products;
            return retrurn1.Where(x => x.Category.Name.ToLower() == name.ToLower());

                
        }

        public Product? GetById(int id)
        {
            return _context.Products
                .FirstOrDefault(c => c.Id == id);
        }

        public IQueryable<Product> GetByPrice(double start, double end)
        {
            IQueryable<Product> retrurn1 = _context.Products;
            return retrurn1.Where(x => x.Price >= start && x.Price <= end);
        }

      

        public bool IsExists(string name)
        {
            return _context.Products
                .Any(c => c.Name.ToLower() == name.ToLower());
        }

        public void Update(Product model)
        {
            var items = _context.Products.OrderBy(w => w.Id).FirstOrDefault(e => e.Id == model.Id);
           
            _context.Entry(items).State = EntityState.Detached;
            _context.Entry(model).State = EntityState.Modified;
            _context.Products.Update(model);
            _context.SaveChanges();
        }
    }
}
