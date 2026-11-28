using Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Contracts;

public sealed record MineralPrice(Mineral Mineral, decimal UnitPrice);
