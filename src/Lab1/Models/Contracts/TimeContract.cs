using Itmo.ObjectOrientedProgramming.Lab1.Models.Fleets;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Contracts;

public sealed class TimeContract : Contract
{
    public TimeContract(AsteroidBelt belt, Fleet fleet, PriceList prices, decimal deadlineHours)
        : base(belt, fleet, prices)
    {
        if (deadlineHours <= 0m)
        {
            throw new ArgumentException("The deadline must be positive");
        }

        DeadlineHours = deadlineHours;
    }

    public decimal DeadlineHours { get; }

    public override string? FindLimitRejection(decimal flightHours)
    {
        if (flightHours + FleetTrip.HoursPerCycle + flightHours > DeadlineHours)
        {
            return "The deadline is unrealistic";
        }

        return null;
    }

    public override bool CanDepart(decimal elapsedHours, decimal flightHours, decimal minedVolume)
    {
        return elapsedHours + flightHours + FleetTrip.HoursPerCycle + flightHours < DeadlineHours;
    }

    public override bool CanStartCycle(decimal elapsedHours, decimal flightHours, decimal minedVolume)
    {
        return elapsedHours + FleetTrip.HoursPerCycle + flightHours <= DeadlineHours;
    }
}
