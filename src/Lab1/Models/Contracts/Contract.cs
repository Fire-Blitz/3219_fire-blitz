using Itmo.ObjectOrientedProgramming.Lab1.Models.Fleets;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Contracts;

public abstract class Contract
{
    protected Contract(AsteroidBelt belt, Fleet fleet, PriceList prices)
    {
        if (belt is null)
        {
            throw new ArgumentException("No asteroid belt was found");
        }

        if (fleet is null)
        {
            throw new ArgumentException("No fleet was found");
        }

        if (prices is null)
        {
            throw new ArgumentException("No price list was found");
        }

        Belt = belt;
        Fleet = fleet;
        Prices = prices;
    }

    public AsteroidBelt Belt { get; }

    public Fleet Fleet { get; }

    public PriceList Prices { get; }

    public virtual string? FindLimitRejection(decimal flightHours) => null;

    public abstract bool CanDepart(decimal elapsedHours, decimal flightHours, decimal minedVolume);

    public abstract bool CanStartCycle(decimal elapsedHours, decimal flightHours, decimal minedVolume);
}
