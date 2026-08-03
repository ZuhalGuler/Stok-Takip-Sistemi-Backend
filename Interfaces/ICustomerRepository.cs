using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Customer;
using StokTakibi.API.Models;

namespace StokTakibi.API.Interfaces;

public interface ICustomerRepository : IGenericRepository<customer>
{
    Task<PagedResult<CustomerDto>> GetCustomersAsync(CustomerQueryDto query);
}