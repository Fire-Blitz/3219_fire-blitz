using Itmo.ObjectOrientedProgramming.Lab1.Models.Ships;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Fleets;

internal sealed class FleetTrip
{
    internal const int HoursPerCycle = 1;
    private readonly IReadOnlyList<Ship> _ships;
    private readonly ICargoPlacementStrategy _placement;
    private readonly decimal[] _freeSpace;
    private int _cycleNumber = 1;

    public FleetTrip(IReadOnlyList<Ship> ships, ICargoPlacementStrategy placement)
    {
        _ships = ships;
        _placement = placement;
        _freeSpace = ships.Select(ship => ship.StorageCapacity).ToArray();
    }

    public decimal Load { get; private set; }

    public decimal MineCycle()
    {
        decimal mined = 0;
        for (int index = 0; index < _ships.Count; index++)
        {
            decimal volume = _ships[index].GetMiningVolume(_cycleNumber);
            if (volume > 0 && TryLoad(index, volume))
                mined += volume;
        }

        Load += mined;
        if (mined > 0)
            _cycleNumber++;

        return mined;
    }

    private bool TryLoad(int producerIndex, decimal volume)
    {
        int[] storageIndices = _placement.GetStorageOrder(producerIndex, _ships.Count).ToArray();
        if (storageIndices.Sum(index => _freeSpace[index]) < volume)
            return false;

        foreach (int index in storageIndices)
        {
            decimal placed = Math.Min(volume, _freeSpace[index]);
            _freeSpace[index] -= placed;
            volume -= placed;
            if (volume == 0)
                break;
        }

        return true;
    }
}
