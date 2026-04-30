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
    public class CommunicationLogController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CommunicationLogController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<CommunicationLogDTO>>> GetAll([FromQuery] int? tenantId)
        {
            var query = _context.CommunicationLogs.AsQueryable();

            if (tenantId.HasValue)
                query = query.Where(c => c.TenantId == tenantId);

            var logs = await query.OrderByDescending(c => c.SentAt).ToListAsync();

            var dtos = logs.Select(c => new CommunicationLogDTO
            {
                Id = c.Id,
                TenantId = c.TenantId,
                Type = c.Type,
                Message = c.Message,
                SentAt = c.SentAt,
                SentBy = c.SentBy
            }).ToList();

            return Ok(dtos);
        }

        [HttpPost]
        public async Task<ActionResult<CommunicationLogDTO>> Create(CommunicationLogDTO dto)
        {
            var log = new CommunicationLog
            {
                TenantId = dto.TenantId,
                Type = dto.Type,
                Message = dto.Message,
                SentAt = DateTime.UtcNow,
                SentBy = dto.SentBy
            };

            _context.CommunicationLogs.Add(log);
            await _context.SaveChangesAsync();

            dto.Id = log.Id;
            dto.SentAt = log.SentAt;
            return Ok(dto);
        }
    }
}