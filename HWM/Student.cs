using System;

namespace HWM;

public class Student : Person
{
    public Student(string name) : base(name)
    {

    }
    public void Studi()
    {
        System.Console.WriteLine("The Student " + name + " is studing"); 
    }
}
