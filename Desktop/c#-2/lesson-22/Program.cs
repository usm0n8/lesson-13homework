const string path = @"C:\Users\НР\Desktop\lesson-22";
const string pathNew = @"C:\Users\НР\Desktop\lesson-22\test";
const string pathNew1 = @"C:\Users\НР\Desktop\lesson-22\test\test2";


if (!Directory.Exists(pathNew))
{
    Directory.CreateDirectory(pathNew);
    System.Console.WriteLine($"[{DateTime.Now}] directory created successfully!");
}

if (!Directory.Exists(pathNew1))
{
    Directory.CreateDirectory(pathNew1);
    System.Console.WriteLine($"[{DateTime.Now}] directory created successfully!");
}

if (Directory.Exists(pathNew1))
{
    Directory.Delete(pathNew1);
    System.Console.WriteLine($"[{DateTime.Now}] directory deleted successfully!");
}


System.Console.WriteLine(Directory.Exists(path));
System.Console.WriteLine(Directory.Exists(pathNew1));

System.Console.WriteLine(Directory.GetCurrentDirectory());

var direct = Directory.GetDirectories(pathNew);
foreach (var item in direct)
{
    System.Console.WriteLine(item);
}

if (!Directory.Exists(pathNew1))
{
    Directory.CreateDirectory(pathNew1);
    System.Console.WriteLine($"[{DateTime.Now}] directory created successfully!");
}

const string pathNew2 = @"C:\Users\НР\Desktop\lesson-22\test2";

if (!Directory.Exists(pathNew1))
{
    Directory.Move(pathNew1, pathNew2);
    System.Console.WriteLine("Moved successfully");
}

System.Console.WriteLine(Directory.GetParent(pathNew1));