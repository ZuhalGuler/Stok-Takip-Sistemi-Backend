using AutoMapper;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Supplier;
using StokTakibi.API.Interfaces;
using StokTakibi.API.Models;

namespace StokTakibi.API.Services;

public class SupplierService
    : GenericService<supplier, SupplierDto, CreateSupplierDto, UpdateSupplierDto>,
      ISupplierService
{
    private readonly ISupplierRepository _supplierRepository;

    public SupplierService(
        ISupplierRepository repository,
        IMapper mapper)
        : base(repository, mapper)
    {
        _supplierRepository = repository;
    }

    public async Task<PagedResult<SupplierDto>> GetSuppliersAsync(
        SupplierQueryDto query)
    {
        return await _supplierRepository.GetSuppliersAsync(query);
    }
}