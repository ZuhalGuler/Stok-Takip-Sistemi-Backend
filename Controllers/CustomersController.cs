using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StokTakibi.API.DTOs.Customer;
using StokTakibi.API.Interfaces;
using StokTakibi.API.Models;

namespace StokTakibi.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerRepository _repository;
    private readonly IMapper _mapper;

    public CustomersController(
        ICustomerRepository repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetCustomers()
    {
        var customers = await _repository.GetAllAsync();

        return Ok(_mapper.Map<List<CustomerDto>>(customers));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCustomer(int id)
    {
        var customer = await _repository.GetByIdAsync(id);

        if (customer == null)
            return NotFound();

        return Ok(_mapper.Map<CustomerDto>(customer));
    }

    [HttpPost]
    public async Task<IActionResult> CreateCustomer(CreateCustomerDto dto)
    {
        var customer = _mapper.Map<customer>(dto);

        customer.created_at = DateTime.Now;

        await _repository.AddAsync(customer);
        await _repository.SaveAsync();

        return CreatedAtAction(
            nameof(GetCustomer),
            new { id = customer.id },
            _mapper.Map<CustomerDto>(customer));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCustomer(int id, UpdateCustomerDto dto)
    {
        if (id != dto.Id)
            return BadRequest();

        var customer = await _repository.GetByIdAsync(id);

        if (customer == null)
            return NotFound();

        _mapper.Map(dto, customer);

        customer.updated_at = DateTime.Now;

        await _repository.UpdateAsync(customer);
        await _repository.SaveAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCustomer(int id)
    {
        var customer = await _repository.GetByIdAsync(id);

        if (customer == null)
            return NotFound();

        await _repository.DeleteAsync(customer);
        await _repository.SaveAsync();

        return Ok(new
        {
            message = "Müşteri başarıyla silindi."
        });
    }
}