namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Fleets;

public sealed class SeparateStorage : ICargoPlacementStrategy
{
    public IEnumerable<int> GetStorageOrder(int producerIndex, int shipCount)
    {
        return new int[] { producerIndex };
    }
}
