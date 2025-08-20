using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VehiclesInterface
{
    public class Motocycle : Vehicle, IDrivable
    {
        // Properties specific to Motocycle
        public string Type { get; set; }


        // Interface implementation
        public void Start()
        {
            Console.WriteLine($"Starting {Type} motocycle engine... ");
        }

        public void Stop()
        {
            Console.WriteLine($"Stopping {Type} motocycle engine... ");
        }
    }
}
