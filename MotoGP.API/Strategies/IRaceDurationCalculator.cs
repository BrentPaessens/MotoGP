using MotoGP.API.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoGP.API.Strategies
{
    public interface IRaceDurationCalculator
    {
        TimeSpan CalculateDuration(Race race);
    }
}
