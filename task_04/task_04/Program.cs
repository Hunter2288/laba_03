namespace task_04
{
    class Employee
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Position { get; set; }
        public float Salary { get; set; }
        public string Department { get; set; }
        public string Email { get; set; }

        public Employee(string name, float salary, string position, string department, int age = -1, string email = "n/a")
        {
            Name = name;
            Salary = salary;
            Position = position;
            Department = department;
            Age = age;
            Email = email;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>();

            Console.WriteLine("Enter number of employees: ");
            int n = int.Parse(Console.ReadLine()!);

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"Enter info about employee #{i + 1}:");

                Console.Write("Name: ");
                string name = Console.ReadLine()!;

                Console.Write("Salary: ");
                float salary = float.Parse(Console.ReadLine()!);

                Console.Write("Position: ");
                string position = Console.ReadLine()!;

                Console.Write("Department: ");
                string department = Console.ReadLine()!;

                Console.Write("Email (or press Enter to skip): ");
                string email = Console.ReadLine()!;
                if (string.IsNullOrWhiteSpace(email))
                    email = "n/a";

                Console.Write("Age (or press Enter to skip): ");
                string ageInput = Console.ReadLine()!;
                int age = -1;
                if (!string.IsNullOrWhiteSpace(ageInput))
                    age = int.Parse(ageInput);

                Employee emp = new Employee(name, salary, position, department, age, email);
                employees.Add(emp);
            }
            var departmentGroups = employees.GroupBy(e => e.Department).Select(g => new{Department = g.Key,AverageSalary = g.Average(e => e.Salary),Employees = g.OrderByDescending(e => e.Salary).ToList()}).OrderByDescending(g => g.AverageSalary).First();

            foreach (var emp in departmentGroups.Employees)
            {
                Console.WriteLine($"{emp.Name} {emp.Salary:F2} {emp.Email} {emp.Age}");
            }

        }
    }
}