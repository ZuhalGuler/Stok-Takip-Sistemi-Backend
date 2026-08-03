using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StokTakibi.API.DTOs.Category;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.Interfaces;

namespace StokTakibi.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    // GET: api/categories
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<CategoryDto>>>> GetCategories(
        [FromQuery] CategoryQueryDto query)
    {
        var result = await _categoryService.GetCategoriesAsync(query);

        return Ok(new ApiResponse<PagedResult<CategoryDto>>
        {
            Success = true,
            Message = "Kategoriler başarıyla listelendi.",
            Data = result
        });
    }

    // GET: api/categories/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<CategoryDto>>> GetCategory(int id)
    {
        var category = await _categoryService.GetByIdAsync(id);

        if (category == null)
        {
            return NotFound(new ApiResponse<CategoryDto>
            {
                Success = false,
                Message = "Kategori bulunamadı."
            });
        }

        return Ok(new ApiResponse<CategoryDto>
        {
            Success = true,
            Message = "Kategori bulundu.",
            Data = category
        });
    }

    // POST: api/categories
    [HttpPost]
    public async Task<ActionResult<ApiResponse<CategoryDto>>> CreateCategory(
        CreateCategoryDto dto)
    {
        var category = await _categoryService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetCategory),
            new { id = category.Id },
            new ApiResponse<CategoryDto>
            {
                Success = true,
                Message = "Kategori başarıyla oluşturuldu.",
                Data = category
            });
    }

    // PUT: api/categories/5
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateCategory(
        int id,
        UpdateCategoryDto dto)
    {
        var updated = await _categoryService.UpdateAsync(id, dto);

        if (!updated)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Kategori bulunamadı."
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Kategori başarıyla güncellendi."
        });
    }

    // DELETE: api/categories/5
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteCategory(int id)
    {
        var deleted = await _categoryService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Kategori bulunamadı."
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Kategori başarıyla silindi."
        });
    }
}