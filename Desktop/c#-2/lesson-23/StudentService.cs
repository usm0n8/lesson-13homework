using System;

namespace lesson_23;

public class StudentService
{
    const string pathFile = @"C:\Users\НР\Desktop\lesson-23\Student\Student.txt";
    private const bool V = true;
    int id = 0;
    public void Create(Student student)
    {
        id++;
        student.Id = id;
        string line = $"{student.Id} {student.Name} {student.SecondName} {student.Age} {student.Address}";
        var a = File.ReadAllLines(pathFile).ToList;
        var b = "";
        // foreach (var item in pathFile)
        // {
        //     var c = (item.CompareTo(student));
        //     if(c = )
        // }
        // if ()
        // {
        // }
            File.AppendAllText(pathFile, line + "\n");
    }
    public void GetAll()
    {
        string text = File.ReadAllText(pathFile);
        System.Console.WriteLine(text);
    }
}
