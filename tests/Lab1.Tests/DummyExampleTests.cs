using Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class DummyExampleTests
{
    [Fact]
    public void Tritanium_Instance_CanBeCreated()
    {
        var tritanium = new Tritanium();

        Assert.Equal("Tritanium", tritanium.Name);
    }
}
