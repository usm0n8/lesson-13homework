using lesson_23;

Student student1 = new("Usmon", "Gaziev", 18, "Shodmoni 89");
Student student2 = new("Usmon1", "Gaziev2", 18, "Shodmoni 89");

StudentService studentService = new();
studentService.Create(student1);
studentService.Create(student2);

studentService.GetAll();
