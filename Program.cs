using System;
using System.Runtime.CompilerServices;

namespace Class_0414_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student s = new Student();
            Console.WriteLine(s.GetName());

           Caller c1= new Caller();
            c1.CallGetName(s);
            c1.CallGetName(new Student());
        }
    }
}
public interface IName
{
    string GetName();
}
public class Person :IName
{
   public string GetName()
    {
        return "Person";
    }
}
public class Student : IName
{
    public string GetName()
    {
        return "Student";
    }
}
public class Teacher : IName
{
    public string GetName()
    {
        return "Teacher";
    }
}
public class Caller
{
    public void CallGetName(IName s)
    {
        Console.WriteLine(s);
    }
}
