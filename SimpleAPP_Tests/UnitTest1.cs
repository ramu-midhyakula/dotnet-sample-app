using SimpleAPP.Controllers;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace SimpleAPP_Tests;

public class UnitTest1
{
    [Fact]
    public void GetStatus_ReturnsRunningStatus()
    {
        // Arrange
        var controller = new ApiController();

        // Act
        var result = controller.GetStatus() as OkObjectResult;
        var value = Assert.IsType<Dictionary<string, string>>(result.Value);
        Assert.Equal("API is running", value["status"]);
    }

    [Fact]
    public void factorial_test()
    {
        var service = new Services.SimpleService();
        Assert.Equal(120, service.Factorial(5));
        Assert.Equal(2, service.Factorial(5));
        Assert.Equal(0, service.Factorial(0));
    }

    [Fact]
    public void Fibonacci_test()
    {
        var service = new Services.SimpleService();
        Assert.Equal(0, service.Fibonacci(0));
        Assert.Equal(1, service.Fibonacci(1));
        Assert.Equal(1, service.Fibonacci(2));
        Assert.Equal(2, service.Fibonacci(3));
        Assert.Equal(3, service.Fibonacci(4));
        Assert.Equal(5, service.Fibonacci(5));
        Assert.Equal(8, service.Fibonacci(6));
    }
    [Fact]
    public void IsPrime_test()
    {
        var service = new Services.SimpleService();
        Assert.False(service.IsPrime(1));
        Assert.True(service.IsPrime(2));
        Assert.True(service.IsPrime(3));
        Assert.False(service.IsPrime(4));
        Assert.True(service.IsPrime(5));
        Assert.False(service.IsPrime(6));
        Assert.True(service.IsPrime(7));
        Assert.False(service.IsPrime(8));
        Assert.False(service.IsPrime(9));
        Assert.False(service.IsPrime(10));
        Assert.True(service.IsPrime(11));
    }
}