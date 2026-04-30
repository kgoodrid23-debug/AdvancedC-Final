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
    public class InvoiceController : ControllerBase
    {
        private readonly AppDbContext _context;

        public InvoiceController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<InvoiceDTO>>> GetAll([FromQuery] string? status)
        {
            var query = _context.Invoices
                .Include(i => i.Tenant)
                .Include(i => i.Property)
                .Include(i => i.LineItems)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status))
                query = query.Where(i => i.Status == status);

            var invoices = await query.ToListAsync();

            var dtos = invoices.Select(i => new InvoiceDTO
            {
                Id = i.Id,
                TenantId = i.TenantId,
                PropertyId = i.PropertyId,
                MaintenanceProjectId = i.MaintenanceProjectId,
                InvoiceDate = i.InvoiceDate,
                DueDate = i.DueDate,
                Status = i.Status,
                TaxRate = i.TaxRate,
                Discount = i.Discount,
                TotalAmount = i.TotalAmount,
                Notes = i.Notes,
                TenantName = $"{i.Tenant.FirstName} {i.Tenant.LastName}",
                PropertyAddress = i.Property.Address,
                LineItems = i.LineItems.Select(l => new InvoiceLineItemDTO
                {
                    Id = l.Id,
                    InvoiceId = l.InvoiceId,
                    Description = l.Description,
                    Type = l.Type,
                    Quantity = l.Quantity,
                    UnitPrice = l.UnitPrice
                }).ToList()
            }).ToList();

            return Ok(dtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InvoiceDTO>> GetById(int id)
        {
            var i = await _context.Invoices
                .Include(i => i.Tenant)
                .Include(i => i.Property)
                .Include(i => i.LineItems)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (i == null) return NotFound();

            return Ok(new InvoiceDTO
            {
                Id = i.Id,
                TenantId = i.TenantId,
                PropertyId = i.PropertyId,
                MaintenanceProjectId = i.MaintenanceProjectId,
                InvoiceDate = i.InvoiceDate,
                DueDate = i.DueDate,
                Status = i.Status,
                TaxRate = i.TaxRate,
                Discount = i.Discount,
                TotalAmount = i.TotalAmount,
                Notes = i.Notes,
                TenantName = $"{i.Tenant.FirstName} {i.Tenant.LastName}",
                PropertyAddress = i.Property.Address,
                LineItems = i.LineItems.Select(l => new InvoiceLineItemDTO
                {
                    Id = l.Id,
                    InvoiceId = l.InvoiceId,
                    Description = l.Description,
                    Type = l.Type,
                    Quantity = l.Quantity,
                    UnitPrice = l.UnitPrice
                }).ToList()
            });
        }

        [HttpPost]
        public async Task<ActionResult<InvoiceDTO>> Create(InvoiceDTO dto)
        {
            var invoice = new Invoice
            {
                TenantId = dto.TenantId,
                PropertyId = dto.PropertyId,
                MaintenanceProjectId = dto.MaintenanceProjectId,
                InvoiceDate = dto.InvoiceDate,
                DueDate = dto.DueDate,
                Status = "Draft",
                TaxRate = dto.TaxRate,
                Discount = dto.Discount,
                TotalAmount = dto.TotalAmount,
                Notes = dto.Notes,
                LineItems = dto.LineItems.Select(l => new InvoiceLineItem
                {
                    Description = l.Description,
                    Type = l.Type,
                    Quantity = l.Quantity,
                    UnitPrice = l.UnitPrice
                }).ToList()
            };

            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();

            dto.Id = invoice.Id;
            return CreatedAtAction(nameof(GetById), new { id = invoice.Id }, dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, InvoiceDTO dto)
        {
            var invoice = await _context.Invoices.FindAsync(id);
            if (invoice == null) return NotFound();

            invoice.Status = dto.Status;
            invoice.TaxRate = dto.TaxRate;
            invoice.Discount = dto.Discount;
            invoice.TotalAmount = dto.TotalAmount;
            invoice.Notes = dto.Notes;
            invoice.DueDate = dto.DueDate;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost("{id}/send")]
        public async Task<IActionResult> Send(int id)
        {
            var invoice = await _context.Invoices.FindAsync(id);
            if (invoice == null) return NotFound();

            invoice.Status = "Sent";
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var invoice = await _context.Invoices.FindAsync(id);
            if (invoice == null) return NotFound();

            _context.Invoices.Remove(invoice);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}