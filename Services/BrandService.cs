using AutoMapper;
using StokTakibi.API.DTOs.Brand;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.Interfaces;
using StokTakibi.API.Models;

namespace StokTakibi.API.Services;

public class BrandService
    : GenericService<brand, BrandDto, CreateBrandDto, UpdateBrandDto>,
      IBrandService
{
    private readonly IBrandRepository _brandRepository;

    public BrandService(
        IBrandRepository repository,
        IMapper mapper)
        : base(repository, mapper)
    {
        _brandRepository = repository;
    }

    public async Task<PagedResult<BrandDto>> GetBrandsAsync(BrandQueryDto query)
    {
        return await _brandRepository.GetBrandsAsync(query);
    }
}