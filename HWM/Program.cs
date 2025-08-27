using HWM;









string a = Console.ReadLine();
string b = Console.ReadLine();
string c = Console.ReadLine();
Student student1 = new Student(a);
Student student2 = new Student(b);
Teacher teacher1 = new Teacher(c);
List<Person> person = new List<Person>();
person.Add(student1);
person.Add(student2);
person.Add(teacher1);
foreach (var item in person)
{
    if (item is Student student)
    {
        student.Studi();
    }
    if (item is Teacher teacher)
    {
        teacher.Explain();    
    }
}
