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
    public class RentPaymentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RentPaymentsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<RentPaymentDTO>>> GetAll([FromQuery] int? tenantId)
        {
            var query = _context.RentPayments.AsQueryable();

            if (tenantId.HasValue)
                query = query.Where(p => p.TenantId == tenantId);

            var payments = await query.ToListAsync();

            var dtos = payments.Select(p => new RentPaymentDTO
            {
                Id = p.Id,
                TenantId = p.TenantId,
                RentScheduleId = p.RentScheduleId,
                Amount = p.Amount,
                PaymentDate = p.PaymentDate,
                PaymentMethod = p.PaymentMethod,
                TransactionReference = p.TransactionReference
            }).ToList();

            return Ok(dtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RentPaymentDTO>> GetById(int id)
        {
            var p = await _context.RentPayments.FindAsync(id);
            if (p == null) return NotFound();

            return Ok(new RentPaymentDTO
            {
                Id = p.Id,
                TenantId = p.TenantId,
                RentScheduleId = p.RentScheduleId,
                Amount = p.Amount,
                PaymentDate = p.PaymentDate,
                PaymentMethod = p.PaymentMethod,
                TransactionReference = p.TransactionReference
            });
        }

        [HttpPost]
        public async Task<ActionResult<RentPaymentDTO>> Create(RentPaymentDTO dto)
        {
            var payment = new RentPayment
            {
                TenantId = dto.TenantId,
                RentScheduleId = dto.RentScheduleId,
                Amount = dto.Amount,
                PaymentDate = dto.PaymentDate,
                PaymentMethod = dto.PaymentMethod,
                TransactionReference = dto.TransactionReference
            };

            _context.RentPayments.Add(payment);
            await _context.SaveChangesAsync();

            dto.Id = payment.Id;
            return CreatedAtAction(nameof(GetById), new { id = payment.Id }, dto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var payment = await _context.RentPayments.FindAsync(id);
            if (payment == null) return NotFound();

            _context.RentPayments.Remove(payment);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}