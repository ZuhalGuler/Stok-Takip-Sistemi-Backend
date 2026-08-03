using StokTakibi.API.DTOs.Category;
using StokTakibi.API.DTOs.Common;

namespace StokTakibi.API.Interfaces;

public interface ICategoryService
    : IGenericService<CategoryDto, CreateCategoryDto, UpdateCategoryDto>
{
    Task<PagedResult<CategoryDto>> GetCategoriesAsync(CategoryQueryDto query);
}