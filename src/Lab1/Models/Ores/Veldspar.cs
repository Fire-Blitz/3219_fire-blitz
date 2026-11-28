using Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals;
using static Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals.Mineral;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Ores;

public record Veldspar()
    : Ore(
        "Veldspar",
        0.1m,
        new MineralAmount(Tritanium, 200));
