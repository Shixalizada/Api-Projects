using EShopApi.Entities;

namespace EShopApi.DTOs;

public class GetAllCategoriesWithProductNames
{
    public string Name { get; set; }

    public List<string> ProductsWithName { get; set; }
}
