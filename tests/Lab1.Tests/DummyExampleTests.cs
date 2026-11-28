using Xunit;
using static Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals.Mineral;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class DummyExampleTests
{
    [Fact]
    public void Tritanium_HasExpectedName()
    {
        Assert.Equal("Tritanium", Tritanium.Name);
    }
}
