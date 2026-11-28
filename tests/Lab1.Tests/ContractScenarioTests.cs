using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Contracts;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Fleets;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Ores;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Ships;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Stations;
using Xunit;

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
            new MineralPrice(new Tritanium(), 4m),
            new MineralPrice(new Pyerite(), 10m),
            new MineralPrice(new Mexallon(), 70m),
            new MineralPrice(new Isogen(), 150m));
        _calculator = new Calculator(new Station(new TaxRate(0m)));
    }

    [Fact(DisplayName = "Сценарий 1. Контракт на срок")]
    public void TimeContract_WithSingleVenture_IsCompleted()
    {
        var contract = new TimeContract(_defaultBelt, _defaultFleet, _defaultPriceList, 6m);

        CalculationResult result = _calculator.Calculate(contract);

        CalculationResult.Completed completed = Assert.IsType<CalculationResult.Completed>(result);
        Assert.Equal(1, completed.Trips);
        Assert.Equal(6m, completed.ElapsedHours);
        Assert.Equal(400m, completed.MinedVolume);
        Assert.Contains(new MineralAmount(new Tritanium(), 8000), completed.Minerals);
        Assert.Equal(0, completed.RemainingOreUnits);
        Assert.Equal(32000m, completed.Revenue);
        Assert.Equal(6000m, completed.Rent);
        Assert.Equal(0m, completed.Tax);
        Assert.Equal(26000m, completed.Profit);
    }

    [Fact(DisplayName = "Сценарий 2. Пустой флот")]
    public void Fleet_WithoutShips_CannotBeCreated()
    {
        Ship[] ships = Array.Empty<Ship>();
        var storage = new SharedStorage();

        Assert.Throws<ArgumentException>(() => new Fleet(ships, storage));
    }

    [Fact(DisplayName = "Сценарий 3. Контракт на объём")]
    public void VolumeContract_WithSingleVenture_IsCompleted()
    {
        var contract = new VolumeContract(_defaultBelt, _defaultFleet, _defaultPriceList, 1000m);

        CalculationResult result = _calculator.Calculate(contract);

        CalculationResult.Completed completed = Assert.IsType<CalculationResult.Completed>(result);
        Assert.Equal(3, completed.Trips);
        Assert.Equal(16m, completed.ElapsedHours);
        Assert.Equal(1000m, completed.MinedVolume);
        Assert.Contains(new MineralAmount(new Tritanium(), 20000), completed.Minerals);
        Assert.Equal(80000m, completed.Revenue);
        Assert.Equal(16000m, completed.Rent);
        Assert.Equal(64000m, completed.Profit);
    }

    [Fact(DisplayName = "Сценарий 4. Отклонение по сроку")]
    public void TimeContract_TooShort_IsRejected()
    {
        var contract = new TimeContract(_defaultBelt, _defaultFleet, _defaultPriceList, 2m);

        CalculationResult result = _calculator.Calculate(contract);

        CalculationResult.Rejected rejected = Assert.IsType<CalculationResult.Rejected>(result);
        Assert.Contains("deadline", rejected.Reason, StringComparison.Ordinal);
    }

    [Fact(DisplayName = "Сценарий 5. Отклонение по прайс-листу")]
    public void Contract_WithIncompletePriceList_IsRejected()
    {
        var belt = new AsteroidBelt("Пояс A", 4m, new Scordite());
        var prices = new PriceList(new MineralPrice(new Tritanium(), 4m));
        var contract = new TimeContract(belt, _defaultFleet, prices, 6m);

        CalculationResult result = _calculator.Calculate(contract);

        CalculationResult.Rejected rejected = Assert.IsType<CalculationResult.Rejected>(result);
        Assert.Contains("Pyerite", rejected.Reason, StringComparison.Ordinal);
    }

    [Fact(DisplayName = "Сценарий 6. Флот без добывающих кораблей")]
    public void VolumeContract_WithOnlyCarrier_IsRejected()
    {
        var fleet = new Fleet(new Ship[] { new Epithal() }, new SharedStorage());
        var contract = new VolumeContract(_defaultBelt, fleet, _defaultPriceList, 500m);

        CalculationResult result = _calculator.Calculate(contract);

        CalculationResult.Rejected rejected = Assert.IsType<CalculationResult.Rejected>(result);
        Assert.Contains("No ship can mine", rejected.Reason, StringComparison.Ordinal);
        Assert.Contains("first cycle", rejected.Reason, StringComparison.Ordinal);
    }

    [Fact(DisplayName = "Сценарий 7. Общее и раздельное хранилище")]
    public void VolumeContract_WithSharedStorage_TakesFewerTripsThanWithSeparateStorage()
    {
        Ship[] ships = { new Venture(), new Epithal() };
        var sharedFleet = new Fleet(ships, new SharedStorage());
        var separateFleet = new Fleet(ships, new SeparateStorage());
        var sharedContract = new VolumeContract(_defaultBelt, sharedFleet, _defaultPriceList, 500m);
        var separateContract = new VolumeContract(_defaultBelt, separateFleet, _defaultPriceList, 500m);

        CalculationResult sharedResult = _calculator.Calculate(sharedContract);
        CalculationResult separateResult = _calculator.Calculate(separateContract);

        CalculationResult.Completed shared = Assert.IsType<CalculationResult.Completed>(sharedResult);
        Assert.Equal(500m, shared.MinedVolume);
        Assert.Equal(1, shared.Trips);
        Assert.Equal(9m, shared.ElapsedHours);

        CalculationResult.Completed separate = Assert.IsType<CalculationResult.Completed>(separateResult);
        Assert.Equal(500m, separate.MinedVolume);
        Assert.Equal(2, separate.Trips);
        Assert.Equal(13m, separate.ElapsedHours);
    }

    [Fact(DisplayName = "Сценарий 8. Налог станции 5%")]
    public void TimeContract_WithFivePercentTax_DeductsTaxFromProfit()
    {
        var contract = new TimeContract(_defaultBelt, _defaultFleet, _defaultPriceList, 6m);
        var calculator = new Calculator(new Station(new TaxRate(0.05m)));

        CalculationResult result = calculator.Calculate(contract);

        CalculationResult.Completed completed = Assert.IsType<CalculationResult.Completed>(result);
        Assert.Equal(32000m, completed.Revenue);
        Assert.Equal(1600m, completed.Tax);
        Assert.Equal(24400m, completed.Profit);
    }

    [Fact(DisplayName = "Сценарий 9. Срок ровно на один рейс")]
    public void TimeContract_WithExactMinimumDeadline_CompletesWithoutTrips()
    {
        var contract = new TimeContract(_defaultBelt, _defaultFleet, _defaultPriceList, 3m);

        CalculationResult result = _calculator.Calculate(contract);

        CalculationResult.Completed completed = Assert.IsType<CalculationResult.Completed>(result);
        Assert.Equal(0, completed.Trips);
        Assert.Equal(0m, completed.ElapsedHours);
        Assert.Equal(0m, completed.Rent);
    }
}
