using SBS.Domain.Aggregates.Invoice;

namespace SBS.Domain.Repositories;

public interface IInvoiceRepository : IRepository<Invoice>
{
    Task<List<Invoice>> GetByCustomerIdAsync(Guid customerId, CancellationToken ct = default);
}
