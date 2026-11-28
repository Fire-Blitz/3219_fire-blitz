using Itmo.ObjectOrientedProgramming.Lab1.Models.Contracts;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Fleets;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Stations;

namespace Itmo.ObjectOrientedProgramming.Lab1;

public sealed class Calculator
{
    private readonly Station _station;

    public Calculator(Station station)
    {
        if (station is null)
        {
            throw new ArgumentException("No station was found");
        }

        _station = station;
    }

    public CalculationResult Calculate(Contract contract)
    {
        if (contract is null)
        {
            throw new ArgumentException("No contract was found");
        }

        decimal flightHours = contract.Fleet.GetFlightHours(contract.Belt.Distance);
        string? rejection = FindRejection(contract, flightHours);
        if (rejection is not null)
            return new CalculationResult.Rejected(rejection);

        Stockpile stockpile = _station.OpenStockpile(contract.Belt.Ore);
        decimal elapsedHours = 0;
        decimal minedVolume = 0;
        int trips = 0;
        while (contract.CanDepart(elapsedHours, flightHours, minedVolume))
        {
            FleetTrip trip = contract.Fleet.StartTrip();
            elapsedHours += flightHours;
            while (contract.CanStartCycle(elapsedHours, flightHours, minedVolume))
            {
                decimal mined = trip.MineCycle();
                if (mined == 0)
                    break;

                minedVolume += mined;
                elapsedHours += FleetTrip.HoursPerCycle;
            }

            elapsedHours += flightHours;
            stockpile.RefineDelivery(trip.Load);
            trips++;
        }

        IReadOnlyList<MineralAmount> minerals = stockpile.GetMinerals();
        decimal revenue = contract.Prices.GetRevenue(minerals);
        return new CalculationResult.Completed(
            elapsedHours,
            trips,
            minedVolume,
            minerals,
            stockpile.RemainingUnits,
            revenue,
            contract.Fleet.GetRent(elapsedHours),
            _station.GetTax(revenue));
    }

    private string? FindRejection(Contract contract, decimal flightHours)
    {
        MineralAmount? unpricedOutput = contract.Belt.Ore.PortionOutput
            .FirstOrDefault(amount => !contract.Prices.HasPriceFor(amount.Mineral));

        if (unpricedOutput is not null)
        {
            return $"No price was found for {unpricedOutput.Mineral.Name}";
        }

        if (contract.Fleet.StartTrip().MineCycle() == 0)
            return "No ship can mine ore on the first cycle";

        return contract.FindLimitRejection(flightHours);
    }
}
