using Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Ores;

public record Kernite()
    : Ore(
        "Kernite",
        1.2m,
        new MineralAmount(new Mexallon(), 30),
        new MineralAmount(new Isogen(), 60));
