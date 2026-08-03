using StokTakibi.API.DTOs.Brand;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.Models;

namespace StokTakibi.API.Interfaces;

public interface IBrandRepository : IGenericRepository<brand>
{
    Task<PagedResult<BrandDto>> GetBrandsAsync(BrandQueryDto query);
}