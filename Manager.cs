using System.Net;

namespace CG_BTTrenLop_Buoi13
{
    public class Manager : Employee
    {
        public string Department;
        public int Bonus;

        public Manager(string name, int age, string address, int salary, int id, string department, int bonus) : 
            base(name, age, address, salary, id)
        {
            this.Name = name;
            this.Age = age;
            this.Address = address;
            this.Salary = salary;
            this.EmployeeId = id;
            this.Department = department;
            this.Bonus = bonus;
        }

        public int TotalIncome()
        {
            return Salary + Bonus;
        }

        public void DisplayManagerInfo()
        {
            Console.WriteLine($"Manager info:" +
                $"\nName: {Name}" +
                $"\nAge: {Age}" +
                $"\nId: {EmployeeId}" +
                $"\nPhong ban: {Department}" +
                $"\nLuong: {Salary}" +
                $"\nThuong: {Bonus}" +
                $"\nTong thu nhap: {TotalIncome()}");
        }
    }
}
