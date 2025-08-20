using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimalSounds
{
    public class Cat : IMakeSound, IFeed
    {
        public void Feed()
        {
            Console.WriteLine("Feeding cat food to cat...");
        }
        
        public void MakeSound()
        {
            Console.WriteLine("Meow");
        }
    }
}
