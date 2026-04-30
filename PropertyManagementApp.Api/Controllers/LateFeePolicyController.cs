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
    public class LateFeePoliciesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LateFeePoliciesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<LateFeePolicyDTO>>> GetAll()
        {
            var policies = await _context.LateFeePolicies.ToListAsync();

            var dtos = policies.Select(p => new LateFeePolicyDTO
            {
                Id = p.Id,
                GracePeriodDays = p.GracePeriodDays,
                FeeType = p.FeeType,
                FeeValue = p.FeeValue,
                PerDayAccrual = p.PerDayAccrual
            }).ToList();

            return Ok(dtos);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, LateFeePolicyDTO dto)
        {
            var policy = await _context.LateFeePolicies.FindAsync(id);
            if (policy == null) return NotFound();

            policy.GracePeriodDays = dto.GracePeriodDays;
            policy.FeeType = dto.FeeType;
            policy.FeeValue = dto.FeeValue;
            policy.PerDayAccrual = dto.PerDayAccrual;

            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}