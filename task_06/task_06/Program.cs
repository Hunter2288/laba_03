using System.Numerics;
using System.Reflection.Metadata;

namespace task_06
{
    internal class Program
    {
        class Engine
        {
            public string Model { get; set; }
            public int Power { get; set; }
            public string Displacement { get; set; }
            public string Efficiency { get; set; }

            public Engine(string model, int power, string displacement = "n/a", string efficiency = "n/a")
            {
                Model = model;
                Power = power;
                Displacement = displacement;
                Efficiency = efficiency;
            }
        }

        class Car
        {
            public string Model { get; set; }
            public Engine Engine { get; set; }
            public string Weight { get; set; }
            public string Color { get; set; }

            public Car(string model, Engine engine, string weight = "n/a", string color = "n/a")
            {
                Model = model;
                Engine = engine;
                Weight = weight;
                Color = color;
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Enter n:");
            int n = int.Parse(Console.ReadLine()!);
            List<Engine> en = new List<Engine>();
            for (int i = 0; i < n; i++)
            {
                string[] parts = Console.ReadLine()!.Split();
                int power = int.Parse(parts[1]);
                Engine engine;

                if (parts.Length == 2)
                {
                    engine = new Engine(parts[0], power);
                }
                else if (parts.Length == 3)
                {
                    engine = new Engine(parts[0], power, parts[2]);
                }
                else
                {
                    engine = new Engine(parts[0], power, parts[2], parts[3]);
                }

                en.Add(engine);
            }

            Console.WriteLine("Enter m:");
            int m = int.Parse(Console.ReadLine()!);
            List<Car> cars = new List<Car>();

            for (int i = 0; i < m; i++)
            {
                string[] parts = Console.ReadLine()!.Split();
                string carModel = parts[0];
                Engine engine = en.Find(e => e.Model == parts[1])!;
                Car car;

                if (parts.Length == 2)
                {
                    car = new Car(carModel, engine);
                }
                else if (parts.Length == 3)
                {
                    car = new Car(carModel, engine, parts[2]);
                }
                else
                {
                    car = new Car(carModel, engine, parts[2], parts[3]);
                }

                cars.Add(car);
            }


            foreach (Car car in cars)
            {
                Console.WriteLine($"{car.Model}:");
                Console.WriteLine($"  {car.Engine.Model}:");
                Console.WriteLine($"    Power: {car.Engine.Power}");
                Console.WriteLine($"    Displacement: {car.Engine.Displacement}");
                Console.WriteLine($"    Efficiency: {car.Engine.Efficiency}");
                Console.WriteLine($"  Weight: {car.Weight} Color: {car.Color}");
            }
        }
    }
}
