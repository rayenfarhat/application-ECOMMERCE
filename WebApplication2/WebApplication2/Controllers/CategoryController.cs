using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication2.Models;
using WebApplication2.Models.Repositories;

namespace WebApplication2.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    [Authorize]
    public class CategoryController : Controller
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryController(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        // Liste des catégories
        [AllowAnonymous]
        public IActionResult Index()
        {
           
            
            var categories = _categoryRepository.GetAll();
            ViewData["Categories"] = categories;
            return View(categories);
        }

        // Détails d’une catégorie
        public IActionResult Details(int id)
        {
            var category = _categoryRepository.GetById(id);
            if (category == null) return NotFound();

            return View(category);
            var categories = _categoryRepository.GetAll();
            ViewData["Categories"] = categories;
        }

        // Formulaire de création
        public IActionResult Create()
        {
            return View();
        }

        // Création POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("CategoryName")] Category category)
        {
            // Debug ModelState
            if (!ModelState.IsValid)
            {
                foreach (var kvp in ModelState)
                    foreach (var error in kvp.Value.Errors)
                        Console.WriteLine($"Propriété : {kvp.Key}, Erreur : {error.ErrorMessage}");

                return View(category);
            }

            try
            {
                _categoryRepository.Add(category);
                Console.WriteLine($"Catégorie ajoutée : {category.CategoryName}");
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Erreur lors de la création : {ex.Message}");
                return View(category);
            }
        }

        // Formulaire de modification
        public IActionResult Edit(int id)
        {
            var category = _categoryRepository.GetById(id);
            if (category == null) return NotFound();
            var categories = _categoryRepository.GetAll();
            ViewData["Categories"] = categories;
            return View(category);
            
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([Bind("CategoryId,CategoryName")] Category category)
        {
            if (!ModelState.IsValid) return View(category);

            try
            {
                _categoryRepository.Update(category);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Erreur lors de la modification : {ex.Message}");
                return View(category);
            }
        }

        // Formulaire de suppression
        public IActionResult Delete(int id)
        {
            var category = _categoryRepository.GetById(id);
                var categories = _categoryRepository.GetAll();
            ViewData["Categories"] = categories;
            if (category == null) return NotFound();
            return View(category);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                _categoryRepository.Delete(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Erreur lors de la suppression : {ex.Message}");
                return View();
            }
        }
    }
}
