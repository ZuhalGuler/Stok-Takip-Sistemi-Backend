using StokTakibi.API.Models;

namespace StokTakibi.API.Interfaces;

public interface IHoldingRepository
{
    Task<List<holding>> GetAllAsync();
    Task<holding?> GetByIdAsync(int id);
    Task AddAsync(holding holding);
    Task UpdateAsync(holding holding);
    Task DeleteAsync(holding holding);
}