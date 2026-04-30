using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PropertyManagementApp.Api.Data;
using PropertyManagementApp.Shared.DTOs;

namespace PropertyManagementApp.Api.Controllers
{
    [ApiController]
    [Authorize(Roles = "admin,landlord")]
    [Route("api/[controller]")]
    public class TenantsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TenantsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/tenants
        [HttpGet]
        public async Task<ActionResult<List<TenantDTO>>> GetAll()
        {
            var tenants = await _context.Tenants
                .Include(t => t.Property)
                .ToListAsync();

            var dtos = tenants.Select(t => new TenantDTO
            {
                Id = t.Id,
                FirstName = t.FirstName,
                LastName = t.LastName,
                Email = t.Email,
                Phone = t.Phone,
                PropertyId = t.PropertyId,
                Unit = t.Unit
            }).ToList();

            return Ok(dtos);
        }

        // GET: api/tenants/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TenantDTO>> GetById(int id)
        {
            var tenant = await _context.Tenants
                .Include(t => t.Property)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tenant == null) return NotFound();

            var dto = new TenantDTO
            {
                Id = tenant.Id,
                FirstName = tenant.FirstName,
                LastName = tenant.LastName,
                Email = tenant.Email,
                Phone = tenant.Phone,
                PropertyId = tenant.PropertyId,
                Unit = tenant.Unit
            };

            return Ok(dto);
        }

        // POST: api/tenants
        [HttpPost]
        public async Task<ActionResult<TenantDTO>> Create(TenantDTO dto)
        {
            var tenant = new Tenant
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone,
                PropertyId = dto.PropertyId,
                Unit = dto.Unit
            };

            _context.Tenants.Add(tenant);
            await _context.SaveChangesAsync();

            dto.Id = tenant.Id;
            return CreatedAtAction(nameof(GetById), new { id = tenant.Id }, dto);
        }

        // PUT: api/tenants/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, TenantDTO dto)
        {
            var tenant = await _context.Tenants.FindAsync(id);
            if (tenant == null) return NotFound();

            tenant.FirstName = dto.FirstName;
            tenant.LastName = dto.LastName;
            tenant.Email = dto.Email;
            tenant.Phone = dto.Phone;
            tenant.PropertyId = dto.PropertyId;
            tenant.Unit = dto.Unit;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/tenants/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var tenant = await _context.Tenants.FindAsync(id);
            if (tenant == null) return NotFound();

            _context.Tenants.Remove(tenant);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}