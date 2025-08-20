using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPGWeaponSystem
{
    public class Staff : IWeapon
    {
        public int MagicPower { get; set; }
        public int Attack()
        {
            // Implement the attack logic for the staff and attack power is saved in MagicPower
            int damageDealt = MagicPower; // Example damage value based on MagicPower
            return damageDealt;
        }
    }
}
