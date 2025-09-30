namespace task_02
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
    internal class Program
    {
        static void Main(string[] args)
        {
            Person pr1 = new Person();
            Console.WriteLine($"Name: {pr1.Name}, Age: {pr1.Age}");
            Person pr2 = new Person("Gosho", 18);
            Console.WriteLine($"Name: {pr2.Name}, Age: {pr2.Age}");
            Person pr3 = new Person(43);
            Console.WriteLine($"Name: {pr3.Name}, Age: {pr3.Age}");
        }
    }
}
