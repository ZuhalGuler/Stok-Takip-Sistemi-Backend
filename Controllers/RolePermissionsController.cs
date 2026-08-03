using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StokTakibi.API.Data;
using StokTakibi.API.Models;

namespace StokTakibi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RolePermissionsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public RolePermissionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET
        [HttpGet]
        public async Task<IActionResult> GetRolePermissions()
        {
            var rolePermissions = await _context.role_permissions
                .Include(x => x.role)
                .Include(x => x.permission)
                .ToListAsync();

            return Ok(rolePermissions);
        }

        // GET/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetRolePermission(int id)
        {
            var rolePermission = await _context.role_permissions
                .Include(x => x.role)
                .Include(x => x.permission)
                .FirstOrDefaultAsync(x => x.id == id);

            if (rolePermission == null)
                return NotFound();

            return Ok(rolePermission);
        }

        // POST
        [HttpPost]
        public async Task<IActionResult> CreateRolePermission(role_permission rolePermission)
        {
            _context.role_permissions.Add(rolePermission);

            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetRolePermission),
                new { id = rolePermission.id }, rolePermission);
        }

        // PUT
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRolePermission(int id, role_permission rolePermission)
        {
            if (id != rolePermission.id)
                return BadRequest();

            _context.Entry(rolePermission).State = EntityState.Modified;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRolePermission(int id)
        {
            var rolePermission = await _context.role_permissions.FindAsync(id);

            if (rolePermission == null)
                return NotFound();

            _context.role_permissions.Remove(rolePermission);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Rol yetkisi başarıyla silindi."
            });
        }
    }
}
