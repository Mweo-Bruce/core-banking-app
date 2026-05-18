using CoreBankingApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CoreBankingApp.Application.Interfaces;

public interface ICustomerRepository
{
    Task AddCustomerAsync(Customer Customer);
}
