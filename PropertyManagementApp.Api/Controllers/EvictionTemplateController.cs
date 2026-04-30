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
    public class EvictionTemplatesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EvictionTemplatesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<EvictionTemplateDTO>>> GetAll()
        {
            var templates = await _context.EvictionTemplates.ToListAsync();

            var dtos = templates.Select(t => new EvictionTemplateDTO
            {
                Id = t.Id,
                Type = t.Type,
                Title = t.Title,
                BodyText = t.BodyText
            }).ToList();

            return Ok(dtos);
        }

        [HttpGet("{type}")]
        public async Task<ActionResult<EvictionTemplateDTO>> GetByType(string type)
        {
            var t = await _context.EvictionTemplates
                .FirstOrDefaultAsync(t => t.Type == type);

            if (t == null) return NotFound();

            return Ok(new EvictionTemplateDTO
            {
                Id = t.Id,
                Type = t.Type,
                Title = t.Title,
                BodyText = t.BodyText
            });
        }

        [HttpPost]
        public async Task<ActionResult<EvictionTemplateDTO>> Create(EvictionTemplateDTO dto)
        {
            var template = new EvictionTemplate
            {
                Type = dto.Type,
                Title = dto.Title,
                BodyText = dto.BodyText
            };

            _context.EvictionTemplates.Add(template);
            await _context.SaveChangesAsync();

            dto.Id = template.Id;
            return Ok(dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, EvictionTemplateDTO dto)
        {
            var template = await _context.EvictionTemplates.FindAsync(id);
            if (template == null) return NotFound();

            template.Type = dto.Type;
            template.Title = dto.Title;
            template.BodyText = dto.BodyText;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var template = await _context.EvictionTemplates.FindAsync(id);
            if (template == null) return NotFound();

            _context.EvictionTemplates.Remove(template);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}