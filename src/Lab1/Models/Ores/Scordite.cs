using Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals;
using static Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals.Mineral;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Ores;

public record Scordite()
    : Ore(
        "Scordite",
        0.15m,
        new MineralAmount(Tritanium, 75),
        new MineralAmount(new Pyerite(), 55));
