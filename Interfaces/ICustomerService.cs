using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Customer;

namespace StokTakibi.API.Interfaces;

public interface ICustomerService
    : IGenericService<CustomerDto, CreateCustomerDto, UpdateCustomerDto>
{
    Task<PagedResult<CustomerDto>> GetCustomersAsync(CustomerQueryDto query);
}