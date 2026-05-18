using CoreBankingApp.Application.Interfaces;
using CoreBankingApp.Domain.Entities;
using CoreBankingApp.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace CoreBankingApp.Infrastructure.Repositories;

public class CustomerRepository(IDbContextFactory<CoreBankingAppDbContext> factory) : ICustomerRepository
{
    private readonly CoreBankingAppDbContext _context = factory.CreateDbContext();

    public async Task AddCustomerAsync(Customer Customer)
    {
        _context.Customers.Add(Customer);
        await _context.SaveChangesAsync();
    }
}
