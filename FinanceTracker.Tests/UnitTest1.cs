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
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-0.01)]
    public void CreateTransaction_WithNonePositiveAmount_ThrowsArgumentException(decimal amount)
    {
        var exception = Assert.Throws<ArgumentException>(() => new Transaction(amount));
        Assert.Equal("amount", exception.ParamName);
    }
}
