

using project.DataAccess;
using System.ComponentModel.DataAnnotations;

namespace project.Repository;

public class ProductRepository
{
    private readonly StepDBContext _stepDBContext;
    public ProductRepository(StepDBContext context)
    {
        _stepDBContext = context;
    }

    public async Task<List<Entities.Product>> GetAllAsync()
    {
        return _stepDBContext.Products.ToList();
    }

    public async Task<Entities.Product> GetAsync(int id)
    {
        return _stepDBContext.Products.SingleOrDefault(p => p.Id == id)!;
    }

    public bool Add(Entities.Product product)
    {
        var result = _stepDBContext.Products.Add(product);
        var saveResult = _stepDBContext.SaveChanges();
        return saveResult > 0;
    }
    public async Task<bool> UpdateAsync(Entities.Product product)
    {
        _stepDBContext.Products.Update(product);
        var saveResult = _stepDBContext.SaveChanges();
        return saveResult > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        _stepDBContext.Products.Remove(await GetAsync(id));
        var saveResult = _stepDBContext.SaveChanges();
        return saveResult > 0;
    }

}
