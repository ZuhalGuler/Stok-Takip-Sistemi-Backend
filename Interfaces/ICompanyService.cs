using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Company;

namespace StokTakibi.API.Interfaces;

public interface ICompanyService
    : IGenericService<CompanyDto, CreateCompanyDto, UpdateCompanyDto>
{
    Task<PagedResult<CompanyDto>> GetCompaniesAsync(CompanyQueryDto query);
}