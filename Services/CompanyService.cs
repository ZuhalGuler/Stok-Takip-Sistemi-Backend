using AutoMapper;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Company;
using StokTakibi.API.Interfaces;
using StokTakibi.API.Models;

namespace StokTakibi.API.Services;

public class CompanyService
    : GenericService<company, CompanyDto, CreateCompanyDto, UpdateCompanyDto>,
      ICompanyService
{
    private readonly ICompanyRepository _companyRepository;

    public CompanyService(
        ICompanyRepository companyRepository,
        IMapper mapper)
        : base(companyRepository, mapper)
    {
        _companyRepository = companyRepository;
    }

    public async Task<PagedResult<CompanyDto>> GetCompaniesAsync(CompanyQueryDto query)
    {
        return await _companyRepository.GetCompaniesAsync(query);
    }
}