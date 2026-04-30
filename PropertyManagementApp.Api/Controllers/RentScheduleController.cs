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
    public class RentSchedulesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RentSchedulesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<RentScheduleDTO>>> GetAll([FromQuery] int? tenantId, [FromQuery] int? propertyId, [FromQuery] string? month)
        {
            var query = _context.RentSchedules
                .Include(r => r.Tenant)
                .Include(r => r.Property)
                .AsQueryable();

            if (tenantId.HasValue)
                query = query.Where(r => r.TenantId == tenantId);

            if (propertyId.HasValue)
                query = query.Where(r => r.PropertyId == propertyId);

            if (!string.IsNullOrEmpty(month) && DateTime.TryParse(month, out var monthDate))
                query = query.Where(r => r.DueDate.Month == monthDate.Month && r.DueDate.Year == monthDate.Year);

            var schedules = await query.ToListAsync();

            var dtos = schedules.Select(r => new RentScheduleDTO
            {
                Id = r.Id,
                TenantId = r.TenantId,
                PropertyId = r.PropertyId,
                BaseRent = r.BaseRent,
                DueDate = r.DueDate,
                Status = r.Status,
                LateFee = r.LateFee,
                TenantName = $"{r.Tenant.FirstName} {r.Tenant.LastName}",
                PropertyAddress = r.Property.Address,
                Unit = r.Tenant.Unit
            }).ToList();

            return Ok(dtos);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<RentScheduleDTO>> GetById(int id)
        {
            var r = await _context.RentSchedules
                .Include(r => r.Tenant)
                .Include(r => r.Property)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (r == null) return NotFound();

            return Ok(new RentScheduleDTO
            {
                Id = r.Id,
                TenantId = r.TenantId,
                PropertyId = r.PropertyId,
                BaseRent = r.BaseRent,
                DueDate = r.DueDate,
                Status = r.Status,
                LateFee = r.LateFee,
                TenantName = $"{r.Tenant.FirstName} {r.Tenant.LastName}",
                PropertyAddress = r.Property.Address,
                Unit = r.Tenant.Unit
            });
        }

        [HttpPost]
        public async Task<ActionResult<RentScheduleDTO>> Create(RentScheduleDTO dto)
        {
            var schedule = new RentSchedule
            {
                TenantId = dto.TenantId,
                PropertyId = dto.PropertyId,
                BaseRent = dto.BaseRent,
                DueDate = dto.DueDate,
                Status = dto.Status,
                LateFee = dto.LateFee
            };

            _context.RentSchedules.Add(schedule);
            await _context.SaveChangesAsync();

            dto.Id = schedule.Id;
            return CreatedAtAction(nameof(GetById), new { id = schedule.Id }, dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, RentScheduleDTO dto)
        {
            var schedule = await _context.RentSchedules.FindAsync(id);
            if (schedule == null) return NotFound();

            schedule.Status = dto.Status;
            schedule.LateFee = dto.LateFee;
            schedule.BaseRent = dto.BaseRent;
            schedule.DueDate = dto.DueDate;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost("{id}/apply-late-fee")]
        public async Task<IActionResult> ApplyLateFee(int id)
        {
            var schedule = await _context.RentSchedules.FindAsync(id);
            if (schedule == null) return NotFound();

            var policy = await _context.LateFeePolicies.FirstOrDefaultAsync();
            if (policy == null) return BadRequest("No late fee policy configured.");

            schedule.LateFee = policy.FeeType == "Percentage"
                ? schedule.BaseRent * (policy.FeeValue / 100)
                : policy.FeeValue;

            schedule.Status = "Late";
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var schedule = await _context.RentSchedules.FindAsync(id);
            if (schedule == null) return NotFound();

            _context.RentSchedules.Remove(schedule);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}