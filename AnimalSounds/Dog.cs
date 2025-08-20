using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimalSounds
{
    public class Dog : IMakeSound, IFeed
    {
        public void Feed()
        {
            Console.WriteLine("Feeding dog food to dog...");
        }

        public void MakeSound()
        {
            Console.WriteLine("Woof");
        }
    }
}
