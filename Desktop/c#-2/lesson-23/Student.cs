using System;

namespace lesson_23;

public class Student
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? SecondName { get; set; }
    public int Age { get; set; }
    public string? Address { get; set; }
    public Student(string name, string surname, int age, string address)
    {
        Name = name;
        SecondName = surname;
        Age = age;
        Address = address;
    }
    public int GetYearOfBirth()
    {
        return DateTime.Now.Year - Age;
    }
    public string FullName()
    {
        return Name + " " + SecondName;
    }
    public int GetAge()
    {
        return Age;
    }
    public string GetAddress()
    {
        return Address;
    }
}
