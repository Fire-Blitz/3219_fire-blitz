using Itmo.ObjectOrientedProgramming.Lab1.Models.Ores;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models;

public sealed class AsteroidBelt
{
    public AsteroidBelt(string name, decimal distance, Ore ore)
    {
        if (distance < 0m)
        {
            throw new ArgumentException("Distance cannot be negative");
        }

        if (ore is null)
        {
            throw new ArgumentException("No ore was found");
        }

        Name = name;
        Distance = distance;
        Ore = ore;
    }

    public string Name { get; }

    public decimal Distance { get; }

    public Ore Ore { get; }
}
