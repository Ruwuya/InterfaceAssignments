namespace RPGWeaponSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Herro Zawarudo!");
            Console.WriteLine("\n--- >w> Just a divider <w< ---\n");
            // Simulate weapon attacks using the different weapon types in the RPGWeaponSystem
            IWeapon sword = new Sword();
            IWeapon staff = new Staff { MagicPower = 20 }; // Example magic power for the staff
            IWeapon bow = new Bow(); // Example range for the bow

            Console.WriteLine($"Sword attack damage: {sword.Attack()}");
            Console.WriteLine($"Staff attack damage: {staff.Attack()}");
            Console.WriteLine($"Bow attack damage: {bow.Attack()}");
        }
    }
}
