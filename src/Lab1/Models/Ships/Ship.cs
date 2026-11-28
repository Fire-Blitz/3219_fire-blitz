namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Ships;

public abstract class Ship
{
    protected Ship(string name, decimal storageCapacity, decimal speed, decimal hourlyRent)
    {
        if (storageCapacity <= 0m)
        {
            throw new ArgumentException("Storage capacity must be positive");
        }

        if (speed <= 0m)
        {
            throw new ArgumentException("Flight speed must be positive");
        }

        Name = name;
        StorageCapacity = storageCapacity;
        Speed = speed;
        HourlyRent = hourlyRent;
    }

    public string Name { get; }

    public decimal StorageCapacity { get; }

    public decimal Speed { get; }

    public decimal HourlyRent { get; }

    public abstract decimal GetMiningVolume(int cycleNumber);
}
