namespace CG_BTTrenLop_Buoi13
{
    public class Student : Person
    {
        public int StudentId;

        public Student(int id, string name, int age, string address) : base(name, age, address)
        {
            this.Name = name;
            this.Age = age;
            this.StudentId = id;
            this.Address = address;
        }
    }
}
