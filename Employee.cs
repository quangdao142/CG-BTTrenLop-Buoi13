namespace CG_BTTrenLop_Buoi13
{
    public class Employee : Person
    {
        public int EmployeeId;
        public int Salary;

        public Employee(string name, int age, string address, int salary, int id) : 
            base(name, age, address)
        {
            this.Name = name;
            this.Age = age;
            this.Address = address;
            this.Salary = salary;
            this.EmployeeId = id;
        }
    }
}
