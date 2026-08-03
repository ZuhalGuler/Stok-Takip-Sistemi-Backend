using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Company;
using StokTakibi.API.Models;

namespace StokTakibi.API.Interfaces;

public interface ICompanyRepository
    : IGenericRepository<company>
{
    Task<PagedResult<CompanyDto>> GetCompaniesAsync(CompanyQueryDto query);
}