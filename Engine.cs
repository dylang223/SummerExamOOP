using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace SummerExam.Models
{
    
    public class Engine
    {
        public FuelType Fuel { get; set; }
        public int HorsePower { get; set; }

        public Engine(FuelType fuel, int horsePower)
        {
            Fuel = fuel;
            HorsePower = horsePower;
        }

        public override string ToString()
        {
            return $"{Fuel} - {HorsePower} HP";
        }
    }
}
