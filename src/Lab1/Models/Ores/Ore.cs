using Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Ores;

public abstract record Ore
{
    private readonly MineralAmount[] _portionOutput;

    protected Ore(string name, decimal unitVolume, params MineralAmount[] portionOutput)
    {
        if (unitVolume <= 0m)
        {
            throw new ArgumentException("Ore volume can't be negative!");
        }

        Name = name;
        UnitVolume = unitVolume;
        _portionOutput = portionOutput.ToArray();
    }

    public string Name { get; }

    public decimal UnitVolume { get; }

    public IReadOnlyList<MineralAmount> PortionOutput => _portionOutput.ToArray();
}
