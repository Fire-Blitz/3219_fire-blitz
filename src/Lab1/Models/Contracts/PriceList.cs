using Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Contracts;

public sealed class PriceList
{
    private readonly Dictionary<Mineral, decimal> _prices;

    public PriceList(params MineralPrice[] prices)
    {
        _prices = prices.ToDictionary(entry => entry.Mineral, entry => entry.UnitPrice);
    }

    public bool HasPriceFor(Mineral mineral) => _prices.ContainsKey(mineral);

    public decimal GetRevenue(IEnumerable<MineralAmount> minerals)
    {
        return minerals.Sum(amount => amount.Units * _prices[amount.Mineral]);
    }
}
