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
    public class WorkLogController : ControllerBase
    {
        private readonly AppDbContext _context;

        public WorkLogController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<WorkLogDTO>>> GetAll([FromQuery] int? projectId)
        {
            var query = _context.WorkLogs.AsQueryable();

            if (projectId.HasValue)
                query = query.Where(w => w.MaintenanceProjectId == projectId);

            var logs = await query.ToListAsync();

            var dtos = logs.Select(w => new WorkLogDTO
            {
                Id = w.Id,
                MaintenanceProjectId = w.MaintenanceProjectId,
                ClockIn = w.ClockIn,
                ClockOut = w.ClockOut,
                GpsLocation = w.GpsLocation,
                Materials = w.Materials,
                Notes = w.Notes,
                ProofPhotoUrl = w.ProofPhotoUrl,
                VendorSignature = w.VendorSignature
            }).ToList();

            return Ok(dtos);
        }

        [HttpPost]
        public async Task<ActionResult<WorkLogDTO>> Create(WorkLogDTO dto)
        {
            var log = new WorkLog
            {
                MaintenanceProjectId = dto.MaintenanceProjectId,
                ClockIn = dto.ClockIn,
                ClockOut = dto.ClockOut,
                GpsLocation = dto.GpsLocation,
                Materials = dto.Materials,
                Notes = dto.Notes,
                ProofPhotoUrl = dto.ProofPhotoUrl,
                VendorSignature = dto.VendorSignature
            };

            _context.WorkLogs.Add(log);
            await _context.SaveChangesAsync();

            dto.Id = log.Id;
            return Ok(dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, WorkLogDTO dto)
        {
            var log = await _context.WorkLogs.FindAsync(id);
            if (log == null) return NotFound();

            log.ClockOut = dto.ClockOut;
            log.Materials = dto.Materials;
            log.Notes = dto.Notes;
            log.ProofPhotoUrl = dto.ProofPhotoUrl;
            log.VendorSignature = dto.VendorSignature;

            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}