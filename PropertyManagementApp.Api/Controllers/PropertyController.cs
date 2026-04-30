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
    public class PropertiesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PropertiesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<PropertyDTO>>> GetAll()
        {
            var properties = await _context.Properties.ToListAsync();

            var dtos = properties.Select(p => new PropertyDTO
            {
                Id = p.Id,
                Address = p.Address,
                City = p.City,
                State = p.State,
                ZipCode = p.ZipCode
            }).ToList();

            return Ok(dtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PropertyDTO>> GetById(int id)
        {
            var property = await _context.Properties.FindAsync(id);
            if (property == null) return NotFound();

            return Ok(new PropertyDTO
            {
                Id = property.Id,
                Address = property.Address,
                City = property.City,
                State = property.State,
                ZipCode = property.ZipCode
            });
        }

        [HttpPost]
        public async Task<ActionResult<PropertyDTO>> Create(PropertyDTO dto)
        {
            var property = new Property
            {
                Address = dto.Address,
                City = dto.City,
                State = dto.State,
                ZipCode = dto.ZipCode
            };

            _context.Properties.Add(property);
            await _context.SaveChangesAsync();

            dto.Id = property.Id;
            return CreatedAtAction(nameof(GetById), new { id = property.Id }, dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, PropertyDTO dto)
        {
            var property = await _context.Properties.FindAsync(id);
            if (property == null) return NotFound();

            property.Address = dto.Address;
            property.City = dto.City;
            property.State = dto.State;
            property.ZipCode = dto.ZipCode;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var property = await _context.Properties.FindAsync(id);
            if (property == null) return NotFound();

            _context.Properties.Remove(property);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}