using System.Globalization;

internal class Program
{
    protected class Vehicle
    {
        public string Make { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public string Colour { get; set; }


        public Vehicle(string make, string model, int year, string colour) {

            Make = make;
            Model = model;
            Year = year;
            Colour = colour;


        }

    }

    class Cars : Vehicle { 

        public int Doors {  get; private set; }

        public Cars(string make, string model, int year, string colour, int doors) : base(make, model, year, colour)
        {
            Doors = doors;
        }
    }

    class Trucks : Vehicle
    {
        public int Weight { get; private set; }
        public Trucks(string make, string model, int year, string colour, int weight) : base(make, model, year, colour)
        {
            Weight = weight;
        }
    }

    class Motorcycles : Vehicle
    {
        public int Wheels { get; private set; }
        public Motorcycles(string make, string model, int year, string colour, int wheels) : base(make, model, year, colour)
        {
            Wheels = wheels;
        }
    }


    private static void Main(string[] args)
    {
        Cars cars = new Cars("Ford", "Focus ST", 2019, "Metallic Blue", 4);
        Trucks trucks = new Trucks("Volvo", "FH16", 2021, "White", 7);
        Motorcycles motorcycles = new Motorcycles("Yamaha", "MT-09", 2022, "Grey", 2);

        Console.WriteLine("Vehicle Listings:");
        Console.WriteLine("------------------");
        Console.WriteLine($"{cars.Make}, {cars.Model}, {cars.Year}, {cars.Colour}, {cars.Doors}");
        Console.WriteLine($"{trucks.Make}, {trucks.Model}, {trucks.Year}, {trucks.Colour}, {trucks.Weight}");
        Console.WriteLine($"{motorcycles.Make}, {motorcycles.Model}, {motorcycles.Year}, {motorcycles.Colour}, {motorcycles.Wheels}");


    }
}