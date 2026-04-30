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
    public class EvictionStepController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EvictionStepController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<EvictionStepDTO>>> GetAll([FromQuery] int? caseId)
        {
            var query = _context.EvictionSteps.AsQueryable();

            if (caseId.HasValue)
                query = query.Where(s => s.EvictionCaseId == caseId);

            var steps = await query.ToListAsync();

            var dtos = steps.Select(s => new EvictionStepDTO
            {
                Id = s.Id,
                EvictionCaseId = s.EvictionCaseId,
                StepName = s.StepName,
                IsComplete = s.IsComplete,
                CompletedAt = s.CompletedAt,
                DueDate = s.DueDate
            }).ToList();

            return Ok(dtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EvictionStepDTO>> GetById(int id)
        {
            var s = await _context.EvictionSteps.FindAsync(id);
            if (s == null) return NotFound();

            return Ok(new EvictionStepDTO
            {
                Id = s.Id,
                EvictionCaseId = s.EvictionCaseId,
                StepName = s.StepName,
                IsComplete = s.IsComplete,
                CompletedAt = s.CompletedAt,
                DueDate = s.DueDate
            });
        }

        [HttpPost]
        public async Task<ActionResult<EvictionStepDTO>> Create(EvictionStepDTO dto)
        {
            var step = new EvictionStep
            {
                EvictionCaseId = dto.EvictionCaseId,
                StepName = dto.StepName,
                IsComplete = false,
                DueDate = dto.DueDate
            };

            _context.EvictionSteps.Add(step);
            await _context.SaveChangesAsync();

            dto.Id = step.Id;
            return CreatedAtAction(nameof(GetById), new { id = step.Id }, dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, EvictionStepDTO dto)
        {
            var step = await _context.EvictionSteps.FindAsync(id);
            if (step == null) return NotFound();

            step.StepName = dto.StepName;
            step.IsComplete = dto.IsComplete;
            step.CompletedAt = dto.IsComplete ? DateTime.UtcNow : null;
            step.DueDate = dto.DueDate;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var step = await _context.EvictionSteps.FindAsync(id);
            if (step == null) return NotFound();

            _context.EvictionSteps.Remove(step);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}