namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Fleets;

public sealed class SharedStorage : ICargoPlacementStrategy
{
    public IEnumerable<int> GetStorageOrder(int producerIndex, int shipCount)
    {
        var storageOrder = new List<int> { producerIndex };
        for (int index = 0; index < shipCount; index++)
        {
            if (index != producerIndex)
            {
                storageOrder.Add(index);
            }
        }

        return storageOrder;
    }
}
