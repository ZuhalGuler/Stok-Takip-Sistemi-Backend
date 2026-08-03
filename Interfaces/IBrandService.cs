using StokTakibi.API.DTOs.Brand;
using StokTakibi.API.DTOs.Common;

namespace StokTakibi.API.Interfaces;

public interface IBrandService
    : IGenericService<BrandDto, CreateBrandDto, UpdateBrandDto>
{
    Task<PagedResult<BrandDto>> GetBrandsAsync(BrandQueryDto query);
}