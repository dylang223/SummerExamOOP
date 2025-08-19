using System;
using SummerExam.Models;

namespace SummerExam
{
    
    public class ElectricBike : Bike
    {
        public int ChargeTime { get; set; }
        public int CurrentCharge { get; set; }

        public ElectricBike(string make, string model, DateTime dateOfManufacture, SummerExam.Models.Engine engine, int chargeTime, int currentCharge)
            : base(make, model, dateOfManufacture, engine)
        {
            ChargeTime = chargeTime;
            CurrentCharge = currentCharge;
        }

        public override string DisplayInfo()
        {
            return base.DisplayInfo() + $"\nCharge Time: {ChargeTime} hours\nCurrent Charge: {CurrentCharge}%";
        }
    }
}
