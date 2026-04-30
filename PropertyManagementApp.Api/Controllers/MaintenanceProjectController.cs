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
    public class MaintenanceProjectsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MaintenanceProjectsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<MaintenanceProjectDTO>>> GetAll([FromQuery] int? propertyId, [FromQuery] string? status)
        {
            var query = _context.MaintenanceProjects
                .Include(m => m.Property)
                .AsQueryable();

            if (propertyId.HasValue)
                query = query.Where(m => m.PropertyId == propertyId);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(m => m.Status == status);

            var projects = await query.ToListAsync();

            var dtos = projects.Select(m => new MaintenanceProjectDTO
            {
                Id = m.Id,
                PropertyId = m.PropertyId,
                Title = m.Title,
                Status = m.Status,
                VendorName = m.VendorName,
                BidAmount = m.BidAmount,
                CreatedAt = m.CreatedAt,
                PropertyAddress = m.Property.Address
            }).ToList();

            return Ok(dtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MaintenanceProjectDTO>> GetById(int id)
        {
            var m = await _context.MaintenanceProjects
                .Include(m => m.Property)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (m == null) return NotFound();

            return Ok(new MaintenanceProjectDTO
            {
                Id = m.Id,
                PropertyId = m.PropertyId,
                Title = m.Title,
                Status = m.Status,
                VendorName = m.VendorName,
                BidAmount = m.BidAmount,
                CreatedAt = m.CreatedAt,
                PropertyAddress = m.Property.Address
            });
        }

        [HttpPost]
        public async Task<ActionResult<MaintenanceProjectDTO>> Create(MaintenanceProjectDTO dto)
        {
            var project = new MaintenanceProject
            {
                PropertyId = dto.PropertyId,
                Title = dto.Title,
                Status = "Bid",
                VendorName = dto.VendorName,
                BidAmount = dto.BidAmount,
                CreatedAt = DateTime.UtcNow
            };

            _context.MaintenanceProjects.Add(project);
            await _context.SaveChangesAsync();

            dto.Id = project.Id;
            return CreatedAtAction(nameof(GetById), new { id = project.Id }, dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, MaintenanceProjectDTO dto)
        {
            var project = await _context.MaintenanceProjects.FindAsync(id);
            if (project == null) return NotFound();

            project.Title = dto.Title;
            project.Status = dto.Status;
            project.VendorName = dto.VendorName;
            project.BidAmount = dto.BidAmount;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var project = await _context.MaintenanceProjects.FindAsync(id);
            if (project == null) return NotFound();

            _context.MaintenanceProjects.Remove(project);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}