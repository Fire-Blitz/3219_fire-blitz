using Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Ores;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Stations;

internal sealed class Stockpile
{
    private const int UnitsPerBatch = 100;
    private readonly Ore _ore;
    private int _refinedBatches;

    public Stockpile(Ore ore)
    {
        _ore = ore;
    }

    public int RemainingUnits { get; private set; }

    public void RefineDelivery(decimal volume)
    {
        int deliveredUnits = (int)(volume / _ore.UnitVolume);
        int availableUnits = checked(RemainingUnits + deliveredUnits);
        _refinedBatches = checked(_refinedBatches + (availableUnits / UnitsPerBatch));
        RemainingUnits = availableUnits % UnitsPerBatch;
    }

    public IReadOnlyList<MineralAmount> GetMinerals()
    {
        return _ore.PortionOutput
            .Select(amount => new MineralAmount(amount.Mineral, checked(amount.Units * _refinedBatches)))
            .ToArray();
    }
}
