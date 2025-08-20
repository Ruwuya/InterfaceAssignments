namespace VehiclesInterface
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Herro Zawarudo!");

            // Create an instance of Car and use its methods
            Car car = new Car
            {
                Brand = "Toyota",
                Model = "Corolla",
                Year = 2020,
                NumberOfDoors = 4
            };
            car.Start();
            Console.WriteLine($"Car: {car.Brand} {car.Model}, Year: {car.Year}, Doors: {car.NumberOfDoors}");
            car.Stop();

            Console.WriteLine("\n----- >w> Ignore meh, me just divider <w< -----\n");

            // Create an instance of Motocycle and use its methods
            Motocycle motocycle = new Motocycle
            {
                Brand = "Harley-Davidson",
                Type = "Cruiser"
            };
            motocycle.Start();
            Console.WriteLine($"Motocycle: {motocycle.Brand}, Type: {motocycle.Type}");
            motocycle.Stop();


            // Extra assignment: Make a list of vehicles and start and stop each vehicle
            Console.WriteLine("\n----- >w> Extra assignment <w< -----\n");
            List<Vehicle> vehicles = new List<Vehicle>
            {
                new Car { Brand = "Honda", Model = "Civic", Year = 2021, NumberOfDoors = 4 },
                new Motocycle { Brand = "Ducati", Type = "Sport" }
            };
            foreach (var vehicle in vehicles)
            {
                if (vehicle is IDrivable drivableVehicle)
                {
                    drivableVehicle.Start();
                    Console.WriteLine($"Vehicle: {vehicle.Brand}");
                    drivableVehicle.Stop();
                }
            }
        }
    }
}
