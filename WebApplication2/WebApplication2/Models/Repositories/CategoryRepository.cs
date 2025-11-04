using WebApplication2.Models;
using WebApplication2.Models.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _context;

    public CategoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public IList<Category> GetAll() => _context.Categories.OrderBy(c => c.CategoryName).ToList();
    public Category GetById(int id) => _context.Categories.Find(id);
    public void Add(Category c) { _context.Categories.Add(c); _context.SaveChanges(); }
    public Category Update(Category c)
    {
        var c1 = _context.Categories.Find(c.CategoryId);
        if (c1 != null)
        {
            c1.CategoryName = c.CategoryName;
            _context.SaveChanges();
        }
        return c1;
    }
    public void Delete(int id)
    {
        var c1 = _context.Categories.Find(id);
        if (c1 != null)
        {
            _context.Categories.Remove(c1);
            _context.SaveChanges();
        }
    }

    public void DeleteAll()
    {
        throw new NotImplementedException();
    }
}
