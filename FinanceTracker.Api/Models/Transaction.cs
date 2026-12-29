using System;
using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace FinanceTracker.Api.Models;

public class Transaction
{
    public int Id {get; set;}
    public decimal Amount {get; set;}
    public TransactionType Type {get; set;}
    public DateOnly? Date {get; set;}
    public string? Note {get; set;}

    public Transaction(decimal amount, TransactionType type, DateOnly? date = null)
    {
    
        if (amount <= 0) 
        {
            throw new ArgumentException ("Amount has to be more than 0", nameof(amount));
            
        }
        Amount = amount;

        Type = type;

        Date = date ?? DateOnly.FromDateTime(DateTime.Today);
    }
    
}