namespace AnimalSounds
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Herro Zawarudo!");

            // Create a list of IMakeSound then call MakeSound on each animal type
            List<IMakeSound> animals = new List<IMakeSound>
            {
                new Cow(),
                new Dog(),
                new Cat(),
            };
            foreach (var animal in animals)
            {
                animal.MakeSound();
            }


            Console.WriteLine("\n----- >w> Ignore meh, me just divider <w< -----\n");


            // Extra assignment: Implement IFeed to dog and cat, then create a list of IFeed and call Feed on each animal type
            List<IFeed> feedableAnimals = new List<IFeed>
            {
                new Dog(),
                new Cat(),
            };
            foreach (var animal in feedableAnimals)
            {
                animal.Feed();
            }
        }
    }
}
