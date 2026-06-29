using CG_BTTrenLop_Buoi13;

Console.WriteLine("\n1. Person va Student");
Student s1 = new Student(1234, "Nguyen Van A", 11, "Ha Noi");
Student s2 = new Student(3456, "Nguyen Thi B", 12, "Hai Phong");
Console.WriteLine($"s1: name: {s1.Name}, id: {s1.StudentId}, age: {s1.Age}");
Console.WriteLine($"s2: name: {s2.Name}, id: {s2.StudentId}, age: {s2.Age}");

Console.WriteLine("\n2. Animal va Dog");
Dog dog = new Dog("Milu");
dog.Eat();
dog.Bark();

Console.WriteLine("\n3. Vehicle va Car");
Car mustang = new Car("Mustang", 2000, 2);
mustang.Display();

Console.WriteLine("\n4. Constructor va base");
Manager manager = new Manager("Giam doc 1", 32, "Ha Noi", 10000000, 134323, "IT", 5000000);
Console.WriteLine($"Manager info: {manager.Name}, salary {manager.Salary}, department {manager.Department}");

Console.WriteLine("\n5. protected");
// s1.Address; lỗi vì Address là biến protected nên chỉ lớp con kế thừa mới truy cập được
// các lớp khác bên ngoài không truy cập được
s1.ShowAddress();

Console.WriteLine("\n6. School Management");
Teacher teacher = new Teacher(2424, "Nguyen Thi C", 32, "Ha Nam");
s1.Display();
teacher.Display();

Console.WriteLine("\n7. He thong dong vat");
Cat cat = new Cat();
cat.Name = "Con meo";
cat.Meow();
Bird bird = new Bird();
bird.Name = "Con chim";
bird.Fly();

Console.WriteLine("\n8. Quan ly nhan vien");
Manager manager1 = new Manager("Quan ly 1", 34, "Quang Ninh", 14000000, 142953, "Nhan su", 2000000);
manager1.DisplayManagerInfo();
Manager manager2 = new Manager("Quan ly 2", 37, "Bac Ning", 17000000, 142953, "Design", 5000000);
manager2.DisplayManagerInfo();
