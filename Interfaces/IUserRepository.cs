using StokTakibi.API.Models;

namespace StokTakibi.API.Interfaces;

public interface IUserRepository : IGenericRepository<user>
{
    Task<List<user>> GetAllWithDetailsAsync();

    Task<user?> GetByIdWithDetailsAsync(int id);

    Task<user?> GetByUsernameAsync(string username);

    Task<user?> GetByEmailAsync(string email);
}