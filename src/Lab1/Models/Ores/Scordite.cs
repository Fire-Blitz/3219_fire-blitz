using Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Ores;

public record Scordite()
    : Ore(
        "Scordite",
        0.15m,
        new MineralAmount(new Tritanium(), 75),
        new MineralAmount(new Pyerite(), 55));
