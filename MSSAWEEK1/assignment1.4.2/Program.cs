Student s = new Student();
s.StudentId = 101;
s.StudentFname = "Ronnie";
s.StudentLname = "Feliz";
s.StudentGrade = 'A';

Console.WriteLine($"Student ID: {s.StudentId}");
Console.WriteLine($"First Name: {s.StudentFname}");
Console.WriteLine($"Last Name: {s.StudentLname}");
Console.WriteLine($"Grade: {s.StudentGrade}");

class Student
{
    private int studentId;
    private string studentFname;
    private string studentLname;
    private char studentGrade;

    public int StudentId
    {
        get { return studentId; }
        set { studentId = value; }
    }
        public string StudentFname
    {
        get { return studentFname; }
        set { studentFname = value; }
    }    public string StudentLname
    {
        get { return studentLname; }
        set { studentLname = value; }
    }

    public char StudentGrade
    {
        get { return studentGrade; }
        set { studentGrade = value; }
    }}