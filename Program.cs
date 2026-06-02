namespace Student_Management_System
{
    public class Instructor(int id, string name, string specialization)
    {
        public int InstructorId = id;
        public string InstructorName = name;
        public string InstructorSpecialization = specialization;

        public string PrintDetails()
        {
            return $"[Instructor ID: {InstructorId}] Name: {InstructorName} | Specialization: {InstructorSpecialization}";
        }
    }

    public class Course(int id, string title, Instructor instructor)
    {
        public int CourseId = id;
        public string CourseTitle = title;
        public Instructor CourseInstructor = instructor;

        public string PrintDetails()
        {
            string instructorName = "None Assigned";
            if (CourseInstructor != null)
            {
                instructorName = CourseInstructor.InstructorName;
            }
            return $"[Course ID: {CourseId}] Title: {CourseTitle} | Instructor: {instructorName}";
        }
    }

    public class Student(int id, string name, int age)
    {
        public int StudentId = id;
        public string StudentName = name;
        public int StudentAge = age;
        public List<Course> CoursesTaken = new List<Course>();

        public bool Enroll(Course course)
        {
            if (course == null)
            {
                return false;
            }
            for (int i = 0; i < CoursesTaken.Count; i++)
            {
                if (CoursesTaken[i].CourseId == course.CourseId)
                {
                    return false;
                }
            }
            CoursesTaken.Add(course);
            return true;
        }
        public string PrintDetails()
        {
            string details = $"[Student ID: {StudentId}] Name: {StudentName} | Age: {StudentAge} | Courses: ";
            if (CoursesTaken.Count == 0)
            {
                details += "None";
            }
            else
            {
                for (int i = 0; i < CoursesTaken.Count; i++)
                {
                    details += CoursesTaken[i].CourseTitle;
                    if (i < CoursesTaken.Count - 1)
                    {
                        details += ", ";
                    }
                }
            }
            return details;
        }
    }

    public class StudentManager
    {
        public List<Student> Students = new List<Student>();
        public List<Course> Courses = new List<Course>();
        public List<Instructor> Instructors = new List<Instructor>();

        public bool AddStudent(Student student)
        {
            if (student == null || FindStudent(student.StudentId) != null)
            {
                return false;
            }
            Students.Add(student);
            return true;
        }

        public bool AddCourse(Course course)
        {
            if (course == null || FindCourse(course.CourseId) != null)
            {
                return false;
            }
            Courses.Add(course);
            return true;
        }

        public bool AddInstructor(Instructor instructor)
        {
            if (instructor == null || FindInstructor(instructor.InstructorId) != null)
            {
                return false;
            }
            Instructors.Add(instructor);
            return true;
        }

        public Student? FindStudent(int studentId)
        {
            foreach (Student s in Students)
            {
                if (s.StudentId == studentId) return s;
            }
            return null;
        }

        public Student? FindStudent(string name)
        {
            for (int i = 0; i < Students.Count; i++)
            {
                Student s = Students[i];
                if (s.StudentName.Equals(name, StringComparison.OrdinalIgnoreCase)) return s;
            }
            return null;
        }

        public Course FindCourse(int courseId)
        {
            foreach (Course c in Courses)
            {
                if (c.CourseId == courseId) return c;
            }
            return null;
        }
        public Course? FindCourse(string title)
        {
            foreach (Course c in Courses)
            {
                if (c.CourseTitle.Equals(title, StringComparison.OrdinalIgnoreCase)) return c;
            }
            return null;
        }

        public Instructor? FindInstructor(int instructorId)
        {
            foreach (Instructor i in Instructors)
            {
                if (i.InstructorId == instructorId) return i;
            }
            return null;
        }
        public bool EnrollStudentInCourse(int studentId, int courseId)
        {
            Student student = FindStudent(studentId);
            Course course = FindCourse(courseId);

            if (student != null && course != null)
            {
                return student.Enroll(course);
            }
            return false;
        }

        public bool UpdateStudent(int studentId, string newName, int newAge)
        {
            Student student = FindStudent(studentId);
            if (student != null)
            {
                student.StudentName = newName;
                student.StudentAge = newAge;
                return true;
            }
            return false;
        }

        public bool DeleteStudent(int studentId)
        {
            Student student = FindStudent(studentId);
            if (student != null)
            {
                Students.Remove(student);
                return true;
            }
            return false;
        }

        public bool IsStudentEnrolledInCourse(int studentId, string courseTitle)
        {
            Student student = FindStudent(studentId);
            if (student != null)
            {
                foreach (Course c in student.CoursesTaken)
                {
                    if (c.CourseTitle.Equals(courseTitle, StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public string? GetInstructorByCourseName(string courseTitle)
        {
            Course course = FindCourse(courseTitle);
            if (course != null && course.CourseInstructor != null)
            {
                return course.CourseInstructor.InstructorName;
            }
            return null;
        }
    }
    internal class Program
    {
        static StudentManager studentsmanager = new StudentManager();

        static void Main()
        {
            bool runApplication = true;

            while (runApplication)
            {
                Console.Clear();

                Console.WriteLine(" Student Management System Menu ");
                Console.WriteLine("\n1. Add Student");
                Console.WriteLine("2. Add Instructor");
                Console.WriteLine("3. Add Course");
                Console.WriteLine("4. Enroll Student in Course");
                Console.WriteLine("5. Show All Students");
                Console.WriteLine("6. Show All Courses");
                Console.WriteLine("7. Show All Instructors");
                Console.WriteLine("8. Find Student by ID or Name)");
                Console.WriteLine("9. Find Course by ID or Name");
                Console.WriteLine("10. Check if the student enrolled in specific course");
                Console.WriteLine("11. Return the instructor name by course name");
                Console.WriteLine("12. Exit");

                Console.Write("Enter your selection : ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter Student ID: ");
                        int studentId = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter Student Name: ");
                        string studentName = Console.ReadLine();

                        Console.Write("Enter Student Age: ");
                        int studentAge = Convert.ToInt32(Console.ReadLine());

                        Student newStudent = new Student(studentId, studentName, studentAge);
                        if
                            (studentsmanager.AddStudent(newStudent))
                            Console.WriteLine("Student added successfully!");
                        else
                            Console.WriteLine("Error: Student ID already exists.");
                        break;

                    case "2":
                        Console.Write("Enter Instructor ID: ");
                        int instructorId = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter Instructor Name: ");
                        string instructorName = Console.ReadLine();

                        Console.Write("Enter Specialization: ");
                        string instructorSpec = Console.ReadLine();


                        Instructor newInstructor = new Instructor(instructorId, instructorName, instructorSpec);
                        if
                            (studentsmanager.AddInstructor(newInstructor))
                            Console.WriteLine("Instructor added!");
                        else
                            Console.WriteLine("Error: Instructor ID already exists.");
                        break;

                    case "3":
                        Console.Write("Enter Course ID: ");
                        int courseId = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter Course Title: ");
                        string courseTitle = Console.ReadLine();

                        Console.Write("Enter Assigned Instructor ID: ");
                        int assignedId = Convert.ToInt32(Console.ReadLine());

                        Instructor instructorMatch = studentsmanager.FindInstructor(assignedId);
                        if (instructorMatch != null)
                        {
                            Course newCourse = new Course(courseId, courseTitle, instructorMatch);
                            if
                                (studentsmanager.AddCourse(newCourse)) 
                                Console.WriteLine("Course created successfully!");
                            else
                                Console.WriteLine("Error: Course ID already exists.");
                        }
                        else
                            Console.WriteLine("Error: Instructor not found!");
                        break;

                    case "4":
                        Console.Write("Enter Student ID: ");
                        int studentIdToEnroll = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter Course ID: ");
                        int courseIdToEnroll = Convert.ToInt32(Console.ReadLine());

                        if
                            (studentsmanager.EnrollStudentInCourse(studentIdToEnroll, courseIdToEnroll))
                            Console.WriteLine("Enrollment complete!");
                        else
                            Console.WriteLine("Enrollment failed.");
                        break;

                    case "5":
                        Console.WriteLine(" Students Registered ");
                        foreach (Student s in studentsmanager.Students) Console.WriteLine(s.PrintDetails());
                        break;

                    case "6":
                        Console.WriteLine(" Available Courses ");
                        foreach (Course c in studentsmanager.Courses) Console.WriteLine(c.PrintDetails());
                        break;

                    case "7":
                        Console.WriteLine(" Available Instructors ");
                        foreach (Instructor i in studentsmanager.Instructors) Console.WriteLine(i.PrintDetails());
                        break;

                    case "8":
                        Console.Write("Search by \n1. ID: \n2. Name: ");
                        string studentSearchType = Console.ReadLine();
                        Student foundStudent = null;

                        if (studentSearchType == "1")
                        {
                            Console.Write("Enter Student ID: ");
                            foundStudent = studentsmanager.FindStudent(int.Parse(Console.ReadLine()));
                        }
                        else
                        {
                            Console.Write("Enter Student Name: ");
                            foundStudent = studentsmanager.FindStudent(Console.ReadLine());
                        }
                        if
                            (foundStudent != null) Console.WriteLine("Result: " + foundStudent.PrintDetails());
                        else
                            Console.WriteLine("No student found.");
                        break;

                    case "9":
                        Console.Write("Search by \n1. ID: \n2. Title: ");
                        string courseSearchType = Console.ReadLine();
                        Course foundCourse = null;

                        if (courseSearchType == "1")
                        {
                            Console.Write("Enter Course ID: ");
                            foundCourse = studentsmanager.FindCourse(int.Parse(Console.ReadLine()));
                        }
                        else
                        {
                            Console.Write("Enter Course Title: ");
                            foundCourse = studentsmanager.FindCourse(Console.ReadLine());
                        }
                        if
                            (foundCourse != null) Console.WriteLine("Result: " + foundCourse.PrintDetails());
                        else
                            Console.WriteLine("No course found.");
                        break;

                    case "10":
                        Console.Write("Enter Student ID: ");
                        int checkStudentId = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter Course Title: ");
                        string checkCourseTitle = Console.ReadLine();

                        if (studentsmanager.IsStudentEnrolledInCourse(checkStudentId, checkCourseTitle))
                            Console.WriteLine("Student is enrolled in this course.");
                        else
                            Console.WriteLine("Student Not enrolled.");
                        break;

                    case "11":
                        Console.Write("Enter Course Title: ");
                        string CourseTitle = Console.ReadLine();
                        string assignedInstructor = studentsmanager.GetInstructorByCourseName(CourseTitle);

                        if (assignedInstructor != null)
                            Console.WriteLine($"Assigned Instructor: {assignedInstructor}");
                        else
                            Console.WriteLine("No Course or Instructor found.");
                        break;

                    case "12":
                        runApplication = false;
                        break;

                    default:
                        Console.WriteLine("Invalid. Choose a number between 1 and 12.");
                        break;
                }

                if (runApplication)
                {
                    Console.WriteLine("\nPress any key to return to menu...");
                    Console.ReadKey();
                }
            }

        }
    }
}
