using AutoMapper;
using StokTakibi.API.DTOs.Category;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.Interfaces;
using StokTakibi.API.Models;

namespace StokTakibi.API.Services;

public class CategoryService
    : GenericService<category, CategoryDto, CreateCategoryDto, UpdateCategoryDto>,
      ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(
        ICategoryRepository repository,
        IMapper mapper)
        : base(repository, mapper)
    {
        _categoryRepository = repository;
    }

    public async Task<PagedResult<CategoryDto>> GetCategoriesAsync(CategoryQueryDto query)
    {
        return await _categoryRepository.GetCategoriesAsync(query);
    }
}