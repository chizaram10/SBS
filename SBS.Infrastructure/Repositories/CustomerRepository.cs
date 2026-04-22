using Microsoft.EntityFrameworkCore;
using SBS.Domain.Aggregates.Customer;
using SBS.Domain.Interfaces.Repositories;
using SBS.Infrastructure.Persistence;

namespace SBS.Infrastructure.Repositories;

public class CustomerRepository(AppDbContext db) : ICustomerRepository
{
    public async Task<Customer?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await db.Customers.FindAsync([id], ct);

    public Task<List<Customer>> GetAllAsync(CancellationToken ct = default) =>
        db.Customers.ToListAsync(ct);

    public async Task AddAsync(Customer customer, CancellationToken ct = default) =>
        await db.Customers.AddAsync(customer, ct);
}
