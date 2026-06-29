namespace CG_BTTrenLop_Buoi13
{
    public class Car : Vehicle
    {
        public int NumberOfDoors;

        public Car(string brand, int year, int numberOfDoors)
        {
            Brand = brand;
            Year = year;
            NumberOfDoors = numberOfDoors;
        }

        public void Display()
        {
            Console.WriteLine($"{Brand} san xuat nam {Year} co {NumberOfDoors} cua");
        }
    }
}
