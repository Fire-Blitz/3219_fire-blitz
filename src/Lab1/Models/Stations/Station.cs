using Itmo.ObjectOrientedProgramming.Lab1.Models.Ores;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Stations;

public sealed class Station
{
    private readonly TaxRate _taxRate;

    public Station(TaxRate taxRate)
    {
        if (taxRate is null)
        {
            throw new ArgumentException("No tax rate was found");
        }

        _taxRate = taxRate;
    }

    public decimal GetTax(decimal revenue) => revenue * _taxRate.Fraction;

    internal Stockpile OpenStockpile(Ore ore) => new Stockpile(ore);
}
