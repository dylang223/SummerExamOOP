using System;
using SummerExam.Models;

namespace SummerExam
{
    
    public class TraditionalBike : Bike
    {
        public bool HasCarrier { get; set; }
        public bool HasBell { get; set; }

        public TraditionalBike(string make, string model, DateTime dateOfManufacture, SummerExam.Models.Engine engine, bool hasCarrier, bool hasBell)
            : base(make, model, dateOfManufacture, new Engine(FuelType.Human, 0))
        {
            HasCarrier = hasCarrier;
            HasBell = hasBell;
        }

        public override string DisplayInfo()
        {
            return base.DisplayInfo() + $"\nHas Carrier: {(HasCarrier ? "Yes" : "No")}\nHas Bell: {(HasBell ? "Yes" : "No")}";
        }
    }
}
