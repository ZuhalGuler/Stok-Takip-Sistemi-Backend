using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Supplier;
using StokTakibi.API.Models;

namespace StokTakibi.API.Interfaces;

public interface ISupplierRepository : IGenericRepository<supplier>
{
    Task<PagedResult<SupplierDto>> GetSuppliersAsync(SupplierQueryDto query);
}