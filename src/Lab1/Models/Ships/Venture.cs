namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Ships;

public sealed class Venture : Ship
{
    public Venture()
        : base("Venture", storageCapacity: 400, speed: 4, hourlyRent: 1000)
    {
    }

    public override decimal GetMiningVolume(int cycleNumber) => 100;
}
