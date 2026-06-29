namespace CG_BTTrenLop_Buoi13
{
    public class Person
    {
        public string Name;
        public int Age;
        protected string Address;

        public Person(string name, int age, string address)
        {
            Name = name;
            Age = age;
            Address = address;
        }

        public void ShowAddress()
        {
            Console.WriteLine($"Show address qua phuong thuc: {Name} co dia chi la {Address}");
        }

        public void Display()
        {
            Console.WriteLine($"name: {Name}, age: {Age}, address: {Address}");
        }
    }
}
