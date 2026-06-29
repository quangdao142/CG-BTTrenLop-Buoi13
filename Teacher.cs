namespace CG_BTTrenLop_Buoi13
{
    public class Teacher : Person
    {
        public int TeacherId;

        public Teacher(int teacherId, string name, int age, string address) : base(name, age, address)
        {
            this.TeacherId = teacherId;
            this.Name = name;
            this.Age = age;
            this.Address = address;
        }
    }
}
