using Itmo.ObjectOrientedProgramming.Lab1.Models.Ships;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Fleets;

public sealed class Fleet
{
    private readonly Ship[] _ships;
    private readonly ICargoPlacementStrategy _placement;

    public Fleet(IEnumerable<Ship> ships, ICargoPlacementStrategy placement)
    {
        _ships = ships.ToArray();
        if (_ships.Length == 0)
            throw new ArgumentException("A fleet needs at least one ship");

        if (placement is null)
        {
            throw new ArgumentException("No cargo placement strategy was found");
        }

        _placement = placement;
    }

    public IReadOnlyList<Ship> Ships => _ships.ToArray();

    public decimal GetFlightHours(decimal distance) => distance / _ships.Min(ship => ship.Speed);

    public decimal GetRent(decimal hours) => hours * _ships.Sum(ship => ship.HourlyRent);

    internal FleetTrip StartTrip() => new FleetTrip(_ships, _placement);
}
