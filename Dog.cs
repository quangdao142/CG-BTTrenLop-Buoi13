namespace CG_BTTrenLop_Buoi13
{
    public class Dog : Animal
    {
        public Dog(string name)
        {
            this.Name = name;
        }

        public void Bark()
        {
            Console.WriteLine($"{Name} bark");
        }
    }
}
