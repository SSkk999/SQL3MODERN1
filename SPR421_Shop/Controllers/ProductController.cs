using AspNetCoreGeneratedDocument;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SPR421_Shop.Models;
using SPR421_Shop.Repositories.Categories;
using SPR421_Shop.Repositories.Products;
using SPR421_Shop.ViewModels;
using System.Runtime.InteropServices;

namespace SPR421_Shop.Controllers
{
    public class ProductController : Controller
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IProductRepository _productRepository;

        public ProductController(ICategoryRepository categoryRepository , IProductRepository productRepository)
        {
            _categoryRepository = categoryRepository;
            _productRepository = productRepository;
        }

        public IActionResult Index()
        {
            IEnumerable<Product> products = _productRepository.Products
               .Include(e => e.Category);
            return View(products);
        }

        public IActionResult Create()
        {
            var viewModel = new CreateProductVM
            {
                Categories = _categoryRepository.Categories
            };
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateProductVM viewModel)
        {
            if (!ModelState.IsValid  )
            {
                viewModel.Categories = _categoryRepository.Categories;
                return View(viewModel);
            }

            //var res = _productRepository.Products.Any(e=> e.Name.ToLower() == viewModel.Name.ToLower());
            var res = _productRepository.IsExists(viewModel.Name);
            
            if (res)
            {
                viewModel.Categories = _categoryRepository.Categories;
                ModelState.AddModelError("Name", $"Продукт \"{viewModel.Name}\" вже існує");
                return View(viewModel);
            }
            if (viewModel.Price == 0)
            {
                viewModel.Categories = _categoryRepository.Categories;
                ModelState.AddModelError("Price","нуль не може бути");
                return View(viewModel);
            }
            if (viewModel.Amount == 0)
            {
                viewModel.Categories = _categoryRepository.Categories; 
                ModelState.AddModelError("Amount", "нуль не може бути");
                return View(viewModel);
            }
            var model = new Product
            {
                Name = viewModel.Name!,
                Description = viewModel.Description,
                CategoryId = viewModel.CategoryId,
                Amount = viewModel.Amount,
                Price = viewModel.Price
            };

            _productRepository.Create(model);
            

            return RedirectToAction("Index");
        }

        public IActionResult Update(int id)
        {
            var model = _productRepository.GetById(id);
            var model2 = _productRepository.Products.Include(e => e.Category);
            var model3 = model2.OrderBy(w => w.Id).LastOrDefault(e => e.Id == model.Id);

            var update = new UpdateProductVM
            {
                Id = model3.Id,
                Name = model3.Name,
                Description = model3.Description,
                Price = model3.Price,
                Amount = model3.Amount,
                CategoryId = model3.CategoryId,
                Categorys = _categoryRepository.Categories.ToList(),
                OldName = model3.Name,


            };

            if (model == null)
            {
                return RedirectToAction("Index");
            }

            return View(update);
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken] // Захист від CSRF атак
        public IActionResult Update(UpdateProductVM viewModel)
        {

            if (!ModelState.IsValid)
            {
                viewModel.Categorys = _categoryRepository.Categories.ToList();
                return View(viewModel);
            }
            Console.WriteLine(viewModel.OldName );
            Console.WriteLine(viewModel.Name);
            if (viewModel.OldName.ToLower() == viewModel.Name.ToLower())
            {

            }
            else
            {
                
                    viewModel.Categorys = _categoryRepository.Categories.ToList();
                    ModelState.AddModelError("Name", $"Продукт \"{viewModel.Name}\" вже існує");
                    return View(viewModel);
                
               
            }





            var items = _productRepository.Products.Include(e => e.Category).OrderBy(w => w.Id).FirstOrDefault(e => e.Id == viewModel.Id);

            




            
            
            var p = new Product
            {
                Id = viewModel.Id,
                Name = viewModel.Name,
                Description = viewModel.Description,
                Price = viewModel.Price,

                Amount = viewModel.Amount,
                CategoryId = viewModel.CategoryId,


            };
           
            _productRepository.Update(p);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var itemsproduct = _productRepository.Products.Include(e => e.Category).FirstOrDefault(e => e.Id == id);

            _productRepository.Delete(itemsproduct);

            return RedirectToAction("Index");
        }
    }
}