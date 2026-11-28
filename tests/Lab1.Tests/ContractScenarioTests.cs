using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Contracts;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Fleets;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Ores;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Ships;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Stations;
using Xunit;
using static Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals.Mineral;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class ContractScenarioTests
{
    private readonly AsteroidBelt _defaultBelt;
    private readonly Fleet _defaultFleet;
    private readonly PriceList _defaultPriceList;
    private readonly Calculator _calculator;

    public ContractScenarioTests()
    {
        _defaultBelt = new AsteroidBelt("Пояс A", 4m, new Veldspar());
        _defaultFleet = new Fleet(new Ship[] { new Venture() }, new SharedStorage());
        _defaultPriceList = new PriceList(
            new MineralPrice(Tritanium, 4m),
            new MineralPrice(new Pyerite(), 10m),
            new MineralPrice(new Mexallon(), 70m),
            new MineralPrice(new Isogen(), 150m));
        _calculator = new Calculator(new Station(new TaxRate(0m)));
    }

    [Fact(DisplayName = "Сценарий 16. Контракт на объём")]
    public void VolumeContract_WithSingleVenture_IsCompleted()
    {
        var contract = new VolumeContract(_defaultBelt, _defaultFleet, _defaultPriceList, 1000m);

        CalculationResult result = _calculator.Calculate(contract);

        CalculationResult.Completed completed = Assert.IsType<CalculationResult.Completed>(result);
        Assert.Equal(3, completed.Trips);
        Assert.Equal(16m, completed.ElapsedHours);
        Assert.Equal(1000m, completed.MinedVolume);
        MineralAmount refined = Assert.Single(completed.Minerals);
        Assert.Same(Tritanium, refined.Mineral);
        Assert.Equal(20000, refined.Units);
        Assert.Equal(80000m, completed.Revenue);
        Assert.Equal(16000m, completed.Rent);
        Assert.Equal(64000m, completed.Profit);
    }
}
