using MotoGP.API.Entities;

namespace MotoGP.API.Strategies
{
    public class DistanceBasedCalculator: IRaceDurationCalculator
    {
        public TimeSpan CalculateDuration(Race race)
        {
            if (race.LapCount <= 0 || race.LapTime <= 0)
                throw new InvalidOperationException();

            return TimeSpan.FromHours( ((race.LapCount * race.Length)/1000)/race.AvgSpeed);
        }
    }
}
