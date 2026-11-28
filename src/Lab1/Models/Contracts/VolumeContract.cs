using Itmo.ObjectOrientedProgramming.Lab1.Models.Fleets;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Contracts;

public sealed class VolumeContract : Contract
{
    public VolumeContract(AsteroidBelt belt, Fleet fleet, PriceList prices, decimal targetVolume)
        : base(belt, fleet, prices)
    {
        if (targetVolume <= 0m)
        {
            throw new ArgumentException("The target volume must be positive");
        }

        TargetVolume = targetVolume;
    }

    public decimal TargetVolume { get; }

    public override bool CanDepart(decimal elapsedHours, decimal flightHours, decimal minedVolume)
    {
        return minedVolume < TargetVolume;
    }

    public override bool CanStartCycle(decimal elapsedHours, decimal flightHours, decimal minedVolume)
    {
        return minedVolume < TargetVolume;
    }
}
