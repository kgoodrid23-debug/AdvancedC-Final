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
    public class EvictionNoticeController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EvictionNoticeController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<EvictionNoticeDTO>>> GetAll([FromQuery] int? caseId)
        {
            var query = _context.EvictionNotices.AsQueryable();

            if (caseId.HasValue)
                query = query.Where(n => n.EvictionCaseId == caseId);

            var notices = await query.ToListAsync();

            var dtos = notices.Select(n => new EvictionNoticeDTO
            {
                Id = n.Id,
                EvictionCaseId = n.EvictionCaseId,
                NoticeType = n.NoticeType,
                NoticeText = n.NoticeText,
                DeliveryMethod = n.DeliveryMethod,
                GeneratedAt = n.GeneratedAt
            }).ToList();

            return Ok(dtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EvictionNoticeDTO>> GetById(int id)
        {
            var n = await _context.EvictionNotices.FindAsync(id);
            if (n == null) return NotFound();

            return Ok(new EvictionNoticeDTO
            {
                Id = n.Id,
                EvictionCaseId = n.EvictionCaseId,
                NoticeType = n.NoticeType,
                NoticeText = n.NoticeText,
                DeliveryMethod = n.DeliveryMethod,
                GeneratedAt = n.GeneratedAt
            });
        }

        [HttpPost]
        public async Task<ActionResult<EvictionNoticeDTO>> Create(EvictionNoticeDTO dto)
        {
            var notice = new EvictionNotice
            {
                EvictionCaseId = dto.EvictionCaseId,
                NoticeType = dto.NoticeType,
                NoticeText = dto.NoticeText,
                DeliveryMethod = dto.DeliveryMethod,
                GeneratedAt = DateTime.UtcNow
            };

            _context.EvictionNotices.Add(notice);
            await _context.SaveChangesAsync();

            dto.Id = notice.Id;
            dto.GeneratedAt = notice.GeneratedAt;
            return CreatedAtAction(nameof(GetById), new { id = notice.Id }, dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, EvictionNoticeDTO dto)
        {
            var notice = await _context.EvictionNotices.FindAsync(id);
            if (notice == null) return NotFound();

            notice.NoticeType = dto.NoticeType;
            notice.NoticeText = dto.NoticeText;
            notice.DeliveryMethod = dto.DeliveryMethod;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var notice = await _context.EvictionNotices.FindAsync(id);
            if (notice == null) return NotFound();

            _context.EvictionNotices.Remove(notice);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}