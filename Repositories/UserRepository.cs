using Microsoft.EntityFrameworkCore;
using StokTakibi.API.Data;
using StokTakibi.API.Interfaces;
using StokTakibi.API.Models;

namespace StokTakibi.API.Repositories;

public class UserRepository
    : GenericRepository<user>, IUserRepository
{
    public UserRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<List<user>> GetAllWithDetailsAsync()
    {
        return await _context.users
            .Include(x => x.company)
            .Include(x => x.role)
            .ToListAsync();
    }

    public async Task<user?> GetByIdWithDetailsAsync(int id)
    {
        return await _context.users
            .Include(x => x.company)
            .Include(x => x.role)
            .FirstOrDefaultAsync(x => x.id == id);
    }

    public async Task<user?> GetByUsernameAsync(string username)
    {
        return await _context.users
            .Include(x => x.company)
            .Include(x => x.role)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.username == username);
    }

    public async Task<user?> GetByEmailAsync(string email)
    {
        return await _context.users
            .Include(x => x.company)
            .Include(x => x.role)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.email == email);
    }
}