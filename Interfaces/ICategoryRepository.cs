using StokTakibi.API.DTOs.Category;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.Models;

namespace StokTakibi.API.Interfaces;

public interface ICategoryRepository : IGenericRepository<category>
{
    Task<PagedResult<CategoryDto>> GetCategoriesAsync(CategoryQueryDto query);
}