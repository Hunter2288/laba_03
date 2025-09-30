namespace task_03
{
    class Person
    {
        string name;
        int age;
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public int Age
        {
            get { return age; }
            set { if (value >= 0) { age = value; } else { age = 0; } }
        }
        public Person() : this("No name", 1) { }
        public Person(int ag) : this("No name", ag) { }
        public Person(string nm, int ag)
        {
            name = nm;
            age = ag;
        }
    }

    class Family
    {
        List<Person> people = new List<Person>();
        public void addMember(Person p)
        {
            people.Add(p);
        }
        public Person GetOldestMember()
        {
            return people.OrderByDescending(p => p.Age).First();
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            int n; 
            Console.WriteLine("Enter number of people:");
            n = int.Parse(Console.ReadLine()!);
            Family family = new Family();
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Enter name of person"); 
                string name = Console.ReadLine()!;
                Console.WriteLine("Enter age of person");
                int age = int.Parse(Console.ReadLine()!);
                Person person = new Person(name, age);
                family.addMember(person);
            }
            Person oldest = family.GetOldestMember();
            Console.WriteLine($"The oldest person is {oldest.Name} with age {oldest.Age}");
        }
    }
}
