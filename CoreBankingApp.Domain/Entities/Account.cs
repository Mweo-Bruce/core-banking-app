using System;
using System.Collections.Generic;
using System.Text;

namespace CoreBankingApp.Domain.Entities;

public class Account
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public decimal Balance { get; set; }
    public Customer Customer { get; set; }
    public List<Transaction>? Transactions { get; set; }
}
