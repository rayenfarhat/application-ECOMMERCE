using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApplication2.Models;
using WebApplication2.Models.Repositories;
using WebApplication2.ViewModels;

namespace WebApplication2.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    [Authorize]
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IWebHostEnvironment _hostingEnvironment;

        public ProductController(IProductRepository productRepository,
                               ICategoryRepository categoryRepository,
                               IWebHostEnvironment hostingEnvironment)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _hostingEnvironment = hostingEnvironment;
        }

        // ✅ Méthode Index unique (fusion des deux précédentes)
        [AllowAnonymous]
        public IActionResult Index(int? categoryId, int page = 1, string search = null)
        {
            int pageSize = 4;  // Nombre de produits par page
            var categories = _categoryRepository.GetAll();
            ViewData["Categories"] = categories;

            IQueryable<Product> productsQuery = _productRepository.GetAllProducts();

            if (categoryId.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.CategoryId == categoryId);
            }

            if (!string.IsNullOrEmpty(search))
            {
                productsQuery = productsQuery.Where(p => p.Name.Contains(search));
            }

            var totalProducts = productsQuery.Count();
            var products = productsQuery.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            ViewBag.TotalPages = (int)Math.Ceiling((double)totalProducts / pageSize);
            ViewBag.CurrentPage = page;
            ViewBag.CategoryId = categoryId;
            ViewBag.Search = search;

            return View(products);
        }

        // ✅ Détails d’un produit
        [AllowAnonymous]
        public ActionResult Details(int id)
        {
            var product = _productRepository.GetById(id);
            var categories = _categoryRepository.GetAll();
            ViewData["Categories"] = categories;

            if (product == null)
                return NotFound();

            return View(product);
        }

        // ✅ GET: Création
        public ActionResult Create()
        {
            var categories = _categoryRepository.GetAll();
            ViewData["Categories"] = categories;
            ViewBag.CategoryId = new SelectList(categories, "CategoryId", "CategoryName");
            return View();
        }

        // ✅ POST: Création
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                string uniqueFileName = null;

                if (model.ImagePath != null)
                {
                    string uploadsFolder = Path.Combine(_hostingEnvironment.WebRootPath, "images");
                    uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ImagePath.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        model.ImagePath.CopyTo(fileStream);
                    }
                }

                Product newProduct = new Product
                {
                    Name = model.Name,
                    Price = model.Price,
                    QteStock = model.QteStock,
                    CategoryId = model.CategoryId,
                    Image = uniqueFileName
                };

                _productRepository.Add(newProduct);
                return RedirectToAction("Details", new { id = newProduct.ProductId });
            }

            ViewBag.CategoryId = new SelectList(_categoryRepository.GetAll(), "CategoryId", "CategoryName");
            return View(model);
        }

        // ✅ GET: Modification
        public ActionResult Edit(int id)
        {
            var categories = _categoryRepository.GetAll();
            ViewData["Categories"] = categories;
            var product = _productRepository.GetById(id);
            if (product == null)
                return NotFound();

            EditViewModel model = new EditViewModel
            {
                ProductId = product.ProductId,
                Name = product.Name,
                Price = product.Price,
                QteStock = product.QteStock,
                CategoryId = product.CategoryId,
                ExistingImagePath = product.Image
            };

            ViewBag.CategoryId = new SelectList(categories, "CategoryId", "CategoryName");
            return View(model);
        }

        // ✅ POST: Modification
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(EditViewModel model)
        {
            ViewBag.CategoryId = new SelectList(_categoryRepository.GetAll(), "CategoryId", "CategoryName");

            if (ModelState.IsValid)
            {
                var product = _productRepository.GetById(model.ProductId);
                if (product == null)
                    return NotFound();

                product.Name = model.Name;
                product.Price = model.Price;
                product.QteStock = model.QteStock;
                product.CategoryId = model.CategoryId;

                if (model.ImagePath != null)
                {
                    if (!string.IsNullOrEmpty(model.ExistingImagePath))
                    {
                        string existingFilePath = Path.Combine(_hostingEnvironment.WebRootPath, "images", model.ExistingImagePath);
                        if (System.IO.File.Exists(existingFilePath))
                            System.IO.File.Delete(existingFilePath);
                    }

                    product.Image = ProcessUploadedFile(model);
                }

                _productRepository.Update(product);
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // ✅ Méthode privée pour gérer l’upload d’image
        [NonAction]
        private string ProcessUploadedFile(EditViewModel model)
        {
            string uniqueFileName = null;
            if (model.ImagePath != null)
            {
                string uploadsFolder = Path.Combine(_hostingEnvironment.WebRootPath, "images");
                uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ImagePath.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    model.ImagePath.CopyTo(fileStream);
                }
            }
            return uniqueFileName;
        }

        // ✅ GET: Suppression
        public ActionResult Delete(int id)
        {
            var categories = _categoryRepository.GetAll();
            ViewData["Categories"] = categories;
            var product = _productRepository.GetById(id);
            if (product == null)
                return NotFound();

            return View(product);
        }

        // ✅ POST: Suppression confirmée
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            _productRepository.Delete(id);
            return RedirectToAction(nameof(Index));
        }

        // ✅ Recherche
        [AllowAnonymous]
        public ActionResult Search(string val)
        {
            var result = _productRepository.FindByName(val);
            return View("Index", result);
        }
    }
}
