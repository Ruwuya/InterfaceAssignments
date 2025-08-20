using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VehiclesInterface
{
    public class Car : Vehicle, IDrivable
    {
        // Properties specific to Car
        public int NumberOfDoors { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }


        // Interface implementation
        public void Start()
        {
            Console.WriteLine($"Starting {Model} car engine...");
        }

        public void Stop()
        {
            Console.WriteLine($"Stopping {Model} car engine...");
        }
    }
}
