using System.ComponentModel;
using System.Globalization;
using System.Xml.Schema;

namespace task_05
{
    class Car
    {
        public string Model { get; set; }
        public double FuelAmount { get; private set; }
        public double FuelConsumptionPerKm { get; private set; }
        public double DistanceTraveled { get; private set; }
        public Car(string model, double fuelAmount, double fuelConsumptionPerKm)
        {
            Model = model;
            FuelAmount = fuelAmount;
            FuelConsumptionPerKm = fuelConsumptionPerKm;
            DistanceTraveled = 0;
        }

        public void Drive(double distants)
        {
            double neededFuel = distants * FuelConsumptionPerKm;
            if (neededFuel <= FuelAmount)
            {

                FuelAmount -= neededFuel;
                DistanceTraveled += distants;
            }
            else
            {
                Console.WriteLine("Not enough fuel to move");
            }
        }
    }
        internal class Program
        {
            static void Main(string[] args)
            {
                List<Car> cars = new List<Car>();
                Console.WriteLine("Enter n: "); 
                int n = int.Parse(Console.ReadLine()!);
                
            for(int i = 0; i < n; i++){
                Console.WriteLine($"Enter info about car nomer {i} : ");
                string model;
                while (true)
                {
                    Console.WriteLine("Model: ");
                    string val = Console.ReadLine()!;
                    bool nm = false; 
                    for(int j = 0; j < cars.Count; j++)
                    {
                        if(val == cars[j].Model)
                        {
                            nm = true;
                            break;
                        }
                    }
                    if (nm)
                    {
                        Console.WriteLine("You list already have the same model please try again.");
                    }
                    else
                    {
                        model = val;
                        break;
                    }
                }
               
                Console.WriteLine("FuelAmount: ");
                double fuelamount = double.Parse(Console.ReadLine()!);
                Console.WriteLine("FuelConsumptionPerKm: ");
                double FuelConsumptionperKm = double.Parse(Console.ReadLine()!);
                
                Car m = new Car(model,fuelamount,FuelConsumptionperKm);
                cars.Add(m);
            }

            foreach(var dp in cars)
            {
                Console.WriteLine($"{dp.Model} {dp.FuelAmount:F2} {dp.FuelConsumptionPerKm}");
            }

            string input;
            Console.WriteLine("Distants: ");
            
            while ((input = Console.ReadLine()!) != "End")
            {
                string[] parts = input.Split();
                if (parts[0] == "Drive")
                {
                    string model = parts[1];
                    double distans = double.Parse(parts[2], CultureInfo.InvariantCulture);

                    Car car = cars.Find(c => c.Model == model);
                    if(car != null)
                    {
                        car.Drive(distans);
                    }
                }
            }
            foreach (var car in cars)
            {
                Console.WriteLine($"{car.Model} {car.FuelAmount:F2} {car.DistanceTraveled}");
            }

        }
        }
}
