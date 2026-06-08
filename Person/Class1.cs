
namespace classPerson
{
    public class Person
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Age { get; set; }
        public string Phone { get; set; }


        public Person(string name, string surname, int age, string phone)
        {
            Name = name;
            Surname = surname;
            Age = age;
            Phone = phone;
        }

        public Person()
        {
            Name = "";
            Surname = "";
            Age = 0;
            Phone = "";
        }

        public virtual void Print()
        {
            Console.WriteLine($"Name: {Name}, Surname: {Surname}, Age: {Age}, Phone: {Phone} ");
        }
    }
}
