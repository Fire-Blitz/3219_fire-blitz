using Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals;

namespace Itmo.ObjectOrientedProgramming.Lab1;

public abstract class CalculationResult
{
    private CalculationResult() { }

    public sealed class Rejected : CalculationResult
    {
        internal Rejected(string reason)
        {
            Reason = reason;
        }

        public string Reason { get; }
    }

    public sealed class Completed : CalculationResult
    {
        private readonly MineralAmount[] _minerals;

        internal Completed(
            decimal elapsedHours,
            int trips,
            decimal minedVolume,
            IReadOnlyList<MineralAmount> minerals,
            int remainingOreUnits,
            decimal revenue,
            decimal rent,
            decimal tax)
        {
            ElapsedHours = elapsedHours;
            Trips = trips;
            MinedVolume = minedVolume;
            _minerals = minerals.ToArray();
            RemainingOreUnits = remainingOreUnits;
            Revenue = revenue;
            Rent = rent;
            Tax = tax;
        }

        public decimal ElapsedHours { get; }

        public int Trips { get; }

        public decimal MinedVolume { get; }

        public IReadOnlyList<MineralAmount> Minerals => _minerals.ToArray();

        public int RemainingOreUnits { get; }

        public decimal Revenue { get; }

        public decimal Rent { get; }

        public decimal Tax { get; }

        public decimal Profit => Revenue - Rent - Tax;
    }
}
