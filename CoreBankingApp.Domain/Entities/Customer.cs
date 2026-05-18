using System;
using System.Collections.Generic;
using System.Text;

namespace CoreBankingApp.Domain.Entities;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string EmailAddress { get; set; }
    public string PhoneNumber { get; set; }
    public List<Account> Accounts { get; set; }
    public List<Transaction>? Transactions { get; set; }
}
