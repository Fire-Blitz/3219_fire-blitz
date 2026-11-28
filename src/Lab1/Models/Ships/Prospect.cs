namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Ships;

public sealed class Prospect : Ship
{
    public Prospect()
        : base("Prospect", storageCapacity: 1000, speed: 5, hourlyRent: 1500)
    {
    }

    public override decimal GetMiningVolume(int cycleNumber)
    {
        if (cycleNumber == 1)
        {
            return 75;
        }

        return 150;
    }
}
