using AutoMapper;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Customer;
using StokTakibi.API.Interfaces;
using StokTakibi.API.Models;

namespace StokTakibi.API.Services;

public class CustomerService
    : GenericService<customer, CustomerDto, CreateCustomerDto, UpdateCustomerDto>,
      ICustomerService
{
    private readonly ICustomerRepository _customerRepository;

    public CustomerService(
        ICustomerRepository repository,
        IMapper mapper)
        : base(repository, mapper)
    {
        _customerRepository = repository;
    }

    public async Task<PagedResult<CustomerDto>> GetCustomersAsync(
        CustomerQueryDto query)
    {
        return await _customerRepository.GetCustomersAsync(query);
    }
}