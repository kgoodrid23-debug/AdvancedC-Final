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
    public class EvictionCaseController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EvictionCaseController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<EvictionCaseDTO>>> GetAll()
        {
            var cases = await _context.EvictionCases
                .Include(e => e.Tenant)
                .Include(e => e.Property)
                .Include(e => e.Steps)
                .Include(e => e.Notices)
                .ToListAsync();

            var dtos = cases.Select(e => new EvictionCaseDTO
            {
                Id = e.Id,
                TenantId = e.TenantId,
                PropertyId = e.PropertyId,
                Reason = e.Reason,
                CaseOpenDate = e.CaseOpenDate,
                Status = e.Status,
                AttorneyNotes = e.AttorneyNotes,
                TenantName = $"{e.Tenant.FirstName} {e.Tenant.LastName}",
                PropertyAddress = e.Property.Address,
                Steps = e.Steps.Select(s => new EvictionStepDTO
                {
                    Id = s.Id,
                    EvictionCaseId = s.EvictionCaseId,
                    StepName = s.StepName,
                    IsComplete = s.IsComplete,
                    CompletedAt = s.CompletedAt,
                    DueDate = s.DueDate
                }).ToList(),
                Notices = e.Notices.Select(n => new EvictionNoticeDTO
                {
                    Id = n.Id,
                    EvictionCaseId = n.EvictionCaseId,
                    NoticeType = n.NoticeType,
                    NoticeText = n.NoticeText,
                    DeliveryMethod = n.DeliveryMethod,
                    GeneratedAt = n.GeneratedAt
                }).ToList()
            }).ToList();

            return Ok(dtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EvictionCaseDTO>> GetById(int id)
        {
            var e = await _context.EvictionCases
                .Include(e => e.Tenant)
                .Include(e => e.Property)
                .Include(e => e.Steps)
                .Include(e => e.Notices)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (e == null) return NotFound();

            return Ok(new EvictionCaseDTO
            {
                Id = e.Id,
                TenantId = e.TenantId,
                PropertyId = e.PropertyId,
                Reason = e.Reason,
                CaseOpenDate = e.CaseOpenDate,
                Status = e.Status,
                AttorneyNotes = e.AttorneyNotes,
                TenantName = $"{e.Tenant.FirstName} {e.Tenant.LastName}",
                PropertyAddress = e.Property.Address,
                Steps = e.Steps.Select(s => new EvictionStepDTO
                {
                    Id = s.Id,
                    EvictionCaseId = s.EvictionCaseId,
                    StepName = s.StepName,
                    IsComplete = s.IsComplete,
                    CompletedAt = s.CompletedAt,
                    DueDate = s.DueDate
                }).ToList(),
                Notices = e.Notices.Select(n => new EvictionNoticeDTO
                {
                    Id = n.Id,
                    EvictionCaseId = n.EvictionCaseId,
                    NoticeType = n.NoticeType,
                    NoticeText = n.NoticeText,
                    DeliveryMethod = n.DeliveryMethod,
                    GeneratedAt = n.GeneratedAt
                }).ToList()
            });
        }

        [HttpPost]
        public async Task<ActionResult<EvictionCaseDTO>> Create(EvictionCaseDTO dto)
        {
            var evictionCase = new EvictionCase
            {
                TenantId = dto.TenantId,
                PropertyId = dto.PropertyId,
                Reason = dto.Reason,
                CaseOpenDate = DateTime.UtcNow,
                Status = "Open",
                AttorneyNotes = string.Empty
            };

            _context.EvictionCases.Add(evictionCase);
            await _context.SaveChangesAsync();

            dto.Id = evictionCase.Id;
            return CreatedAtAction(nameof(GetById), new { id = evictionCase.Id }, dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, EvictionCaseDTO dto)
        {
            var evictionCase = await _context.EvictionCases.FindAsync(id);
            if (evictionCase == null) return NotFound();

            evictionCase.Status = dto.Status;
            evictionCase.AttorneyNotes = dto.AttorneyNotes;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut("{id}/steps/{stepId}")]
        public async Task<IActionResult> CompleteStep(int id, int stepId)
        {
            var step = await _context.EvictionSteps
                .FirstOrDefaultAsync(s => s.Id == stepId && s.EvictionCaseId == id);

            if (step == null) return NotFound();

            step.IsComplete = true;
            step.CompletedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost("{id}/notices")]
        public async Task<ActionResult<EvictionNoticeDTO>> AddNotice(int id, EvictionNoticeDTO dto)
        {
            var notice = new EvictionNotice
            {
                EvictionCaseId = id,
                NoticeType = dto.NoticeType,
                NoticeText = dto.NoticeText,
                DeliveryMethod = dto.DeliveryMethod,
                GeneratedAt = DateTime.UtcNow
            };

            _context.EvictionNotices.Add(notice);
            await _context.SaveChangesAsync();

            dto.Id = notice.Id;
            dto.GeneratedAt = notice.GeneratedAt;
            return Ok(dto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var evictionCase = await _context.EvictionCases.FindAsync(id);
            if (evictionCase == null) return NotFound();

            _context.EvictionCases.Remove(evictionCase);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}