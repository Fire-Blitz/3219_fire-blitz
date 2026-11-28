using Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Ores;

public record Veldspar()
    : Ore(
        "Veldspar",
        0.1m,
        new MineralAmount(new Tritanium(), 200));
