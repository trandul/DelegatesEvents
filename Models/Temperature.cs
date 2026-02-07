using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegatesEvents.Models
{
    /// <summary>
    /// Климатические данные
    /// </summary>
    internal class Temperature
    {
        public DateOnly Date { get; set; }
        public double AvgTemp { get; set; }
    }
}
