namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Fleets;

public interface ICargoPlacementStrategy
{
    IEnumerable<int> GetStorageOrder(int producerIndex, int shipCount);
}
