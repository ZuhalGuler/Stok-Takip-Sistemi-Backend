
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StokTakibi.API.Data;
using StokTakibi.API.Models;
using Microsoft.AspNetCore.Authorization;
namespace StokTakibi.API.Controllers
{       
        [Authorize]
        [ApiController]
        [Route("api/[controller]")]

        public class HoldingsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public HoldingsController(ApplicationDbContext context)
        {
            _context=context;
        }     
        //get
        [HttpGet]
        public async Task<IActionResult> GetHoldings()
        {
            var holdings = await _context.holdings.ToListAsync();
            return Ok(holdings);
        }   
        
        
            [HttpGet("{id}")]
            public async Task<IActionResult>  GetHolding(int id)
        {
            var holding = await _context.holdings.FindAsync(id);
            if(holding == null)
                return NotFound();

            return Ok(holding);    

        }
        //post
        [HttpPost]
        public async Task<IActionResult> CreateHolding(holding holding)
        {
            _context.holdings.Add(holding);
            await _context.SaveChangesAsync();
            return Ok(holding);
        }
        //put
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateHolding(int id , holding holding)
        {
            if(id !=holding.id)
            return BadRequest();

            _context.Entry(holding).State=EntityState.Modified;

            await _context.SaveChangesAsync();
            return Ok(holding);
        }
        //delete
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHolding(int id)
        {
            var holding = await _context.holdings.FindAsync(id);

            if (holding==null)
            return NotFound();
            _context.holdings.Remove(holding);
            await _context.SaveChangesAsync();
            return Ok(new
            {
                message="Holding başarıyla silindi."
            });
        }
    }



}