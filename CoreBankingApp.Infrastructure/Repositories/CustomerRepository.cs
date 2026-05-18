using CoreBankingApp.Application.Interfaces;
using CoreBankingApp.Domain.Entities;
using CoreBankingApp.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace CoreBankingApp.Infrastructure.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly CoreBankingAppDbContext _context;

    public CustomerRepository(IDbContextFactory<CoreBankingAppDbContext> factory)
    {
        _context = factory.CreateDbContext();
    }

    public Task AddCustomerAsync(Customer Customer)
    {
        throw new NotImplementedException();
    }
}
