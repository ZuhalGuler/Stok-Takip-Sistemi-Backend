using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StokTakibi.API.DTOs.Brand;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.Interfaces;

namespace StokTakibi.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class BrandsController : ControllerBase
{
    private readonly IBrandService _brandService;

    public BrandsController(IBrandService brandService)
    {
        _brandService = brandService;
    }

    // GET api/brands
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<BrandDto>>>> GetBrands(
        [FromQuery] BrandQueryDto query)
    {
        var result = await _brandService.GetBrandsAsync(query);

        return Ok(new ApiResponse<PagedResult<BrandDto>>
        {
            Success = true,
            Message = "Markalar başarıyla listelendi.",
            Data = result
        });
    }

    // GET api/brands/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<BrandDto>>> GetBrand(int id)
    {
        var brand = await _brandService.GetByIdAsync(id);

        if (brand == null)
        {
            return NotFound(new ApiResponse<BrandDto>
            {
                Success = false,
                Message = "Marka bulunamadı."
            });
        }

        return Ok(new ApiResponse<BrandDto>
        {
            Success = true,
            Message = "Marka bulundu.",
            Data = brand
        });
    }

    // POST api/brands
    [HttpPost]
    public async Task<ActionResult<ApiResponse<BrandDto>>> CreateBrand(CreateBrandDto dto)
    {
        var brand = await _brandService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetBrand),
            new { id = brand.Id },
            new ApiResponse<BrandDto>
            {
                Success = true,
                Message = "Marka başarıyla oluşturuldu.",
                Data = brand
            });
    }

    // PUT api/brands/5
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateBrand(
        int id,
        UpdateBrandDto dto)
    {
        var updated = await _brandService.UpdateAsync(id, dto);

        if (!updated)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Marka bulunamadı."
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Marka başarıyla güncellendi."
        });
    }

    // DELETE api/brands/5
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteBrand(int id)
    {
        var deleted = await _brandService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Marka bulunamadı."
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Marka başarıyla silindi."
        });
    }
}