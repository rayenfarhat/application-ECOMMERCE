using System.Collections.Generic;

namespace WebApplication2.Models.Repositories
{
    public interface IProductRepository
    {
        Product? GetById(int id);                        // Récupérer un produit par ID
        IList<Product> GetAll();    
        // Récupérer tous les produits
        void Add(Product product);   
        // Ajouter un produit
        void Update(Product product); 
        
        // Mettre à jour un produit
        void Delete(int id);    
        // Supprimer un produit par ID
        IList<Product> GetProductsByCategID(int? categId); // Produits par catégorie
        IList<Product> FindByName(string name);
        public IQueryable<Product> GetAllProducts();
        // Chercher par nom ou catégorie
    }
}
