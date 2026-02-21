using EShopApi.Context;
using EShopApi.DTOs;
using EShopApi.Entities;

namespace EShopApi.Repositories;

public class CategoryRepository : BaseRepository<Category>
{
    public CategoryRepository(EShopApiDbContext context) : base(context)
    {
    }

    public List<GetAllCategoriesWithProductNames> GetAllCategoriesWithProductNames()
    {
        var result = _context.Categories
            .Select(c => new GetAllCategoriesWithProductNames
            {
                Name = c.Name,
                ProductsWithName = c.Products.Select(p => p.Name).ToList()
            })
            .ToList();

        return result;
    }
}
