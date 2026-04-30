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
    public class InvoiceLineItemController : ControllerBase
    {
        private readonly AppDbContext _context;

        public InvoiceLineItemController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<InvoiceLineItemDTO>>> GetAll([FromQuery] int? invoiceId)
        {
            var query = _context.InvoiceLineItems.AsQueryable();

            if (invoiceId.HasValue)
                query = query.Where(l => l.InvoiceId == invoiceId);

            var items = await query.ToListAsync();

            var dtos = items.Select(l => new InvoiceLineItemDTO
            {
                Id = l.Id,
                InvoiceId = l.InvoiceId,
                Description = l.Description,
                Type = l.Type,
                Quantity = l.Quantity,
                UnitPrice = l.UnitPrice
            }).ToList();

            return Ok(dtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InvoiceLineItemDTO>> GetById(int id)
        {
            var l = await _context.InvoiceLineItems.FindAsync(id);
            if (l == null) return NotFound();

            return Ok(new InvoiceLineItemDTO
            {
                Id = l.Id,
                InvoiceId = l.InvoiceId,
                Description = l.Description,
                Type = l.Type,
                Quantity = l.Quantity,
                UnitPrice = l.UnitPrice
            });
        }

        [HttpPost]
        public async Task<ActionResult<InvoiceLineItemDTO>> Create(InvoiceLineItemDTO dto)
        {
            var item = new InvoiceLineItem
            {
                InvoiceId = dto.InvoiceId,
                Description = dto.Description,
                Type = dto.Type,
                Quantity = dto.Quantity,
                UnitPrice = dto.UnitPrice
            };

            _context.InvoiceLineItems.Add(item);
            await _context.SaveChangesAsync();

            dto.Id = item.Id;
            return CreatedAtAction(nameof(GetById), new { id = item.Id }, dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, InvoiceLineItemDTO dto)
        {
            var item = await _context.InvoiceLineItems.FindAsync(id);
            if (item == null) return NotFound();

            item.Description = dto.Description;
            item.Type = dto.Type;
            item.Quantity = dto.Quantity;
            item.UnitPrice = dto.UnitPrice;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.InvoiceLineItems.FindAsync(id);
            if (item == null) return NotFound();

            _context.InvoiceLineItems.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}