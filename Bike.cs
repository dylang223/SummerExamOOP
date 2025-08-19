using System;
using SummerExam.Models;

namespace SummerExam
{
   
    public abstract class Bike
    {
        public string Make { get; set; }
        public string Model { get; set; }
        public DateTime DateOfManufacture { get; set; }
        public Engine Engine { get; set; }

        public Bike(string make, string model, DateTime dateOfManufacture, Engine engine)
        {
            Make = make;
            Model = model;
            DateOfManufacture = dateOfManufacture;
            Engine = engine;
        }

        public override string ToString()
        {
            return $"{Make} {Model} ({TypeName})";
        }

        public virtual string DisplayInfo()
        {
            return $"Make: {Make}\nModel: {Model}\nYear: {DateOfManufacture.Year}\nFuel: {Engine.Fuel}\nHorsepower: {Engine.HorsePower}";
        }

        public string TypeName
        {
            get
            {
                if (this is MotorBike) return "MOTORBIKE";
                if (this is ElectricBike) return "ELECTRICBIKE";
                if (this is TraditionalBike) return "TRADITIONALBIKE";
                return "BIKE";
            }
        }
    }
}
