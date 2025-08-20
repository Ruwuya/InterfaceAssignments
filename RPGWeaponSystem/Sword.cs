using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPGWeaponSystem
{
    public class Sword : IWeapon
    {
        public int Attack()
        {
            // Logic for attacking with a sword saves the value of damage dealt
            int damageDealt = 10; // Example damage value
            return damageDealt;
        }
    }
}
