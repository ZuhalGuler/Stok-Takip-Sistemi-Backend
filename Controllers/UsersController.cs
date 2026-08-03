using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StokTakibi.API.DTOs.User;
using StokTakibi.API.Interfaces;
using StokTakibi.API.Models;
using StokTakibi.API.Services;

namespace StokTakibi.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _repository;
    private readonly IMapper _mapper;
    private readonly PasswordService _passwordService;

    public UsersController(
        IUserRepository repository,
        IMapper mapper,
        PasswordService passwordService)
    {
        _repository = repository;
        _mapper = mapper;
        _passwordService = passwordService;
    }

    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _repository.GetAllWithDetailsAsync();

        var result = _mapper.Map<List<UserDto>>(users);

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetUser(int id)
    {
        var user = await _repository.GetByIdWithDetailsAsync(id);

        if (user == null)
            return NotFound();

        return Ok(_mapper.Map<UserDto>(user));
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser(CreateUserDto dto)
    {
        var user = _mapper.Map<user>(dto);

        user.password_hash = _passwordService.Hash(dto.Password);
        user.created_at = DateTime.Now;

        await _repository.AddAsync(user);
        await _repository.SaveAsync();

        return CreatedAtAction(
            nameof(GetUser),
            new { id = user.id },
            _mapper.Map<UserDto>(user));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(int id, UpdateUserDto dto)
    {
        if (id != dto.Id)
            return BadRequest();

        var user = await _repository.GetByIdAsync(id);

        if (user == null)
            return NotFound();

        _mapper.Map(dto, user);

        user.updated_at = DateTime.Now;

        await _repository.UpdateAsync(user);
        await _repository.SaveAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var user = await _repository.GetByIdAsync(id);

        if (user == null)
            return NotFound();

        await _repository.DeleteAsync(user);
        await _repository.SaveAsync();

        return Ok(new
        {
            message = "Kullanıcı başarıyla silindi."
        });
    }
}