using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPGWeaponSystem
{
    public class Bow : IWeapon
    {
        public int Attack()
        {
            // Implements the attack logic for the Bow saves the random attack value in a variable
            Random random = new Random();
            int attackValue = random.Next(5, 15); // Random value between 5 and 15
            return attackValue;

        }
    }
}
