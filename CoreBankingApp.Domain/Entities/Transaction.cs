using System;
using System.Collections.Generic;
using System.Text;

namespace CoreBankingApp.Domain.Entities;

public class Transaction
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public int AccountId { get; set; }
    public decimal Amount { get; set; }
    public int CustomerId { get; set; }
}
