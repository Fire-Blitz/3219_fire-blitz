namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Ships;

public sealed class Epithal : Ship
{
    public Epithal()
        : base("Epithal", storageCapacity: 3000, speed: 2, hourlyRent: 500)
    {
    }

    public override decimal GetMiningVolume(int cycleNumber) => 0;
}
