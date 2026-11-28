namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Stations;

public sealed class TaxRate
{
    public TaxRate(decimal fraction)
    {
        if (fraction < 0m || fraction > 1m)
        {
            throw new ArgumentException("The tax rate must be between zero and one");
        }

        Fraction = fraction;
    }

    public decimal Fraction { get; }
}
