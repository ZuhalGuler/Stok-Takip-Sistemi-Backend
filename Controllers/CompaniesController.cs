using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Company;
using StokTakibi.API.Interfaces;

namespace StokTakibi.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CompaniesController : ControllerBase
{
    private readonly ICompanyService _companyService;

    public CompaniesController(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<CompanyDto>>>> GetCompanies(
        [FromQuery] CompanyQueryDto query)
    {
        var result = await _companyService.GetCompaniesAsync(query);

        return Ok(new ApiResponse<PagedResult<CompanyDto>>
        {
            Success = true,
            Message = "Firmalar başarıyla listelendi.",
            Data = result
        });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<CompanyDto>>> GetCompany(int id)
    {
        var company = await _companyService.GetByIdAsync(id);

        if (company == null)
        {
            return NotFound(new ApiResponse<CompanyDto>
            {
                Success = false,
                Message = "Firma bulunamadı."
            });
        }

        return Ok(new ApiResponse<CompanyDto>
        {
            Success = true,
            Message = "Firma bulundu.",
            Data = company
        });
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<CompanyDto>>> CreateCompany(CreateCompanyDto dto)
    {
        var company = await _companyService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetCompany),
            new { id = company.Id },
            new ApiResponse<CompanyDto>
            {
                Success = true,
                Message = "Firma başarıyla oluşturuldu.",
                Data = company
            });
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateCompany(
        int id,
        UpdateCompanyDto dto)
    {
        var updated = await _companyService.UpdateAsync(id, dto);

        if (!updated)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Firma bulunamadı."
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Firma başarıyla güncellendi."
        });
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteCompany(int id)
    {
        var deleted = await _companyService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Firma bulunamadı."
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Firma başarıyla silindi."
        });
    }
}