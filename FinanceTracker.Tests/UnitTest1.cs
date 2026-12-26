using FinanceTracker.Api.Models;
namespace FinanceTracker.Tests;

public class TransactionTests
{
    [Fact]
    public void CreateTransaction_WithZeroAmount_ThrowsArgumentException()
    {
        var exception = Assert.Throws<ArgumentException>(() => new Transaction(0));
        Assert.Equal("amount", exception.ParamName);
    }
}
