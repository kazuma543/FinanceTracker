using System;

namespace FinanceTracker.Api.Models;

public class Transaction
{
    public int Id {get; set;}
    public decimal Amount {get; set;}
    public TransactionType Type {get; set;}
    public DateOnly Date {get; set;}
    public string? Note {get; set;}

    public Transaction(decimal amount)
    {
        
    }
}