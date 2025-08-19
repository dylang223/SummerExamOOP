using System;
using SummerExam.Models;

namespace SummerExam
{
   
    public class MotorBike : Bike
    {
        public int TankCapacity { get; set; }
        public int MaxSpeed { get; set; }

        public MotorBike(string make, string model, DateTime dateOfManufacture, SummerExam.Models.Engine engine, int tankCapacity, int maxSpeed)
            : base(make, model, dateOfManufacture, engine)
        {
            TankCapacity = tankCapacity;
            MaxSpeed = maxSpeed;
        }

        public override string DisplayInfo()
        {
            return base.DisplayInfo() + $"\nTank Capacity: {TankCapacity} litres\nMax Speed: {MaxSpeed} kph";
        }
    }
}
