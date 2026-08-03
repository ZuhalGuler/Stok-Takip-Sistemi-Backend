using StokTakibi.API.Data;
using StokTakibi.API.Interfaces;
using StokTakibi.API.Models;

namespace StokTakibi.API.Repositories;

public class HoldingRepository
    : GenericRepository<holding>, IHoldingRepository
{
    public HoldingRepository(ApplicationDbContext context)
        : base(context)
    {
    }
}