using System.Runtime;
using FinanceTracker.Api.Models;
namespace FinanceTracker.Tests;

public class TransactionTests
{
    /*[Fact]
    public void CreateTransaction_WithZeroAmount_ThrowsArgumentException()
    {
        var exception = Assert.Throws<ArgumentException>(() => new Transaction(0));
        Assert.Equal("amount", exception.ParamName);
    }*/
    /*[Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-0.01)]
    public void CreateTransaction_WithNonePositiveAmount_ThrowsArgumentException(decimal amount)
    {
        var exception = Assert.Throws<ArgumentException>(() => new Transaction(amount));
        Assert.Equal("amount", exception.ParamName);
    }*/

    /*[Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-0.01)]
    public void WithNonPositiveAmount_ThrowsArgumentException(decimal amount)
    {
        TransactionType type = TransactionType.Income;
        var exception = Assert.Throws<ArgumentException>(() => new Transaction(amount,type));
        Assert.Equal("amount", exception.ParamName);
    }*/
    [Fact]
    public void CreateTransaction_WithValidValues_SetsProperties()
    {
        decimal amount = 100;
        TransactionType type = TransactionType.Expense;
        DateOnly? date = new DateOnly(2026, 12, 27);
        var transaction = new Transaction(amount, type, date);
        Assert.Equal(amount, transaction.Amount);
        Assert.Equal(type, transaction.Type);
        Assert.Equal(date, transaction.Date);
    }
}
