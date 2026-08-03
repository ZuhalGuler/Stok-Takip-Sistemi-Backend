using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Supplier;

namespace StokTakibi.API.Interfaces;

public interface ISupplierService
    : IGenericService<SupplierDto, CreateSupplierDto, UpdateSupplierDto>
{
    Task<PagedResult<SupplierDto>> GetSuppliersAsync(SupplierQueryDto query);
}