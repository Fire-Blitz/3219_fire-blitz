using Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Ores;

public record Pyroxeres()
    : Ore("Pyroxeres", 0.3m, new MineralAmount(new Pyerite(), 45), new MineralAmount(new Mexallon(), 15));
