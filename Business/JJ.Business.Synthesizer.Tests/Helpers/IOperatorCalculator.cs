#pragma warning disable IDE0005 // Redundant using
#pragma warning disable IDE0130 // Namespace != folder

using JJ.Persistence.Synthesizer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JJ.Business.Synthesizer
{
    internal interface IOperatorCalculator
    {
        double CalculateValue(Outlet outlet, double time);
    }
}
