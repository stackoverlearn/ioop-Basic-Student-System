namespace StudentSystem
{
    internal class Program
    {
        public static void DisplayMenu()
        {
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("");
            Console.WriteLine("STUDENT SYSTEM");
            Console.WriteLine("**************");
            Console.WriteLine("");
            Console.WriteLine("1. Add new student");
            Console.WriteLine("2. Delete student (by name)");
            Console.WriteLine("3. View student (by name)");
            Console.WriteLine("4. View all students");
            Console.WriteLine("5. Exit");
        }

        public static void DisplayErrorMessage(string message)
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Clear();
            Console.WriteLine(message);
        }

        public static void AddNewStudent(List<string> names, List<int> grades)
        {
            Console.Clear();
            Console.Write("Enter student name: ");
            string studentName = Console.ReadLine().Trim();

            Console.Write("Enter student grade: ");
            int studentGrade = Convert.ToInt32(Console.ReadLine());

            names.Add(studentName);
            grades.Add(studentGrade);
        }

        public static void DeleteStudent(List<string> names, List<int> grades)
        {
            Console.Clear();
            Console.Write("Enter student name: ");
            string studentName = Console.ReadLine();
            bool studentFound = false;

            // Loop the list and find a match with studentName
            for (int i = 0; i < names.Count; i++)
            {
                if (names[i].ToLower() == studentName.ToLower())
                {
                    // Remove name at index [i]
                    names.RemoveAt(i);
                    // Remove grade at index [i]
                    grades.RemoveAt(i);
                    studentFound = true;
                    break;
                }
            }

            if (!studentFound)
            {
                DisplayErrorMessage("Student not found!\n");
            }
        }

        public static void ViewStudent(List<string> names, List<int> grades)
        {
            Console.Clear();
            Console.Write("Enter student name: ");
            string studentName = Console.ReadLine();
            bool studentFound = false;

            // Loop the list and find a match with studentName
            for (int i = 0; i < names.Count; i++)
            {
                if (names[i].ToLower() == studentName.ToLower())
                {
                    // Display name/grade at index [i]
                    Console.WriteLine("Student {0} has grade {1}\n", names[i], grades[i]);
                    studentFound = true;
                    break;
                }
            }

            if (!studentFound)
            {
                DisplayErrorMessage("Student not found!\n");
            }
        }

        public static void ListAllStudents(List<string> names, List<int> grades)
        {
            Console.Clear();
            if (names.Count == 0)
            {
                DisplayErrorMessage("There are no students!\n");
            }
            else
            {
                for (int i = 0; i < names.Count(); i++)
                {
                    Console.WriteLine("Student {0} has grade: {1}\n", names[i], grades[i]);
                }
            }
        }

        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Clear();

            // Create two lists
            List<string> studentNames = new List<string>();
            List<int> studentGrades = new List<int>();

            // Display menu
            while (true)
            {
                DisplayMenu();

                Console.Write("Enter option: ");
                int option = Convert.ToInt32(Console.ReadLine());
                switch (option)
                {
                    case 1:
                        // Call a function to add a new student 
                        AddNewStudent(studentNames, studentGrades);
                        break;
                    case 2:
                        // Call a function to delete student by name 
                        DeleteStudent(studentNames, studentGrades);
                        break;
                    case 3:
                        // Call a function to view student by name 
                        ViewStudent(studentNames, studentGrades);
                        break;
                    case 4:
                        // Call a function to list all students
                        ListAllStudents(studentNames, studentGrades);
                        break;
                    case 5:
                        Console.WriteLine("Thank you for using STUDENT SYSTEM!\n");
                        break;
                }

                if (option == 5)
                {
                    break;
                }
            }

        }
    }
}
