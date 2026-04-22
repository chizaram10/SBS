using Microsoft.EntityFrameworkCore;
using SBS.Domain.Aggregates.Invoice;
using SBS.Domain.Interfaces.Repositories;
using SBS.Infrastructure.Persistence;

namespace SBS.Infrastructure.Repositories;

public class InvoiceRepository(AppDbContext db) : IInvoiceRepository
{
    public async Task<Invoice?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await db.Invoices.FindAsync([id], ct);

    public Task<List<Invoice>> GetAllAsync(CancellationToken ct = default) =>
        db.Invoices.ToListAsync(ct);

    public Task<List<Invoice>> GetByCustomerIdAsync(Guid customerId, CancellationToken ct = default) =>
        db.Invoices.Where(i => i.CustomerId == customerId).ToListAsync(ct);

    public async Task AddAsync(Invoice invoice, CancellationToken ct = default) =>
        await db.Invoices.AddAsync(invoice, ct);
}
