using Microsoft.EntityFrameworkCore;
using WebApplication2.Models;
using System.Collections.Generic;
using System.Linq;

namespace WebApplication2.Models.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        // Récupérer tous les produits (IQueryable pour pagination)
        public IQueryable<Product> GetAllProducts()
        {
            return _context.Products
                           .Include(p => p.Category)
                           .OrderBy(p => p.Name)
                           .AsQueryable();
        }

        // Récupérer tous les produits sous forme de liste
        public IList<Product> GetAll()
        {
            return _context.Products
                           .Include(p => p.Category)
                           .OrderBy(p => p.Name)
                           .ToList();
        }

        // Récupérer un produit par ID
        public Product? GetById(int id)
        {
            return _context.Products
                           .Include(p => p.Category)
                           .SingleOrDefault(p => p.ProductId == id);
        }

        // Ajouter un produit
        public void Add(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
        }

        // Mettre à jour un produit
        public void Update(Product product)
        {
            var existing = _context.Products.Find(product.ProductId);
            if (existing != null)
            {
                existing.Name = product.Name;
                existing.Price = product.Price;
                existing.QteStock = product.QteStock;
                existing.CategoryId = product.CategoryId;
                existing.Image = product.Image;

                _context.SaveChanges();
            }
        }

        // Supprimer un produit par ID
        public void Delete(int id)
        {
            var product = _context.Products.Find(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }
        }

        // Chercher des produits par nom ou catégorie
        public IList<Product> FindByName(string name)
        {
            return _context.Products
                .Include(p => p.Category)
                .Where(p => p.Name.Contains(name) || p.Category.CategoryName.Contains(name))
                .ToList();
        }

        // Récupérer les produits d’une catégorie spécifique
        public IList<Product> GetProductsByCategID(int? categId)
        {
            return _context.Products
                .Where(p => p.CategoryId == categId)
                .Include(p => p.Category)
                .OrderBy(p => p.ProductId)
                .ToList();
        }
    }
}
