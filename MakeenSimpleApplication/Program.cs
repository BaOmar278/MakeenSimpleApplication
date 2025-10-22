using System.Security.Cryptography.X509Certificates;

namespace MakeenSimpleApplication
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int choice = -1;

            while (choice != 0)
            {
                Console.Clear(); 
                Console.WriteLine("\t\t\t Welcome To My Second Assignment in Makeen \t\t\t");
                Console.WriteLine("=============================================================");
                Console.WriteLine("This is me Asma, Choose what you want to try: ");
                Console.WriteLine("1. Quiz Application");
                Console.WriteLine("2. Inventory Management System");
                Console.WriteLine("3. Student Grade Management System");
                Console.WriteLine("4. To-Do List Application");
                Console.WriteLine("5. Library Book Borrowing System");
                Console.WriteLine("6. Parking Lot System");
                Console.WriteLine("0. Exit");
                Console.WriteLine("=============================================================");
                Console.Write("Enter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input! Please enter a number.");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        QuizApp();
                        break;
                    case 2:
                        InventorySystem();
                        break;
                    case 3:
                        StudentGradeManagement();
                        break;
                    case 4:
                        ToDoListApp();
                        break;
                    case 5:
                        LibrarySystem();
                        break;
                    case 6:
                        ParkingLotSystem();
                        break;
                    case 0:
                        Console.WriteLine("Thank you for using the application! Goodbye!");
                        break;
                    default:
                        Console.WriteLine($"Mmmm Why did you choose {choice}? It is not in my list.");
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void QuizApp()
        {
            Console.Clear();
            string[] questions = {
            "If your computer suddenly makes weird noises, what should you do?",
            "What does the programmer usually drink while coding?",
            "When the code doesn't work, what's the universal solution?",
            "Why do programmers love dark mode?",
            "What happens if you delete System32?"
        };

            string[,] options = {
            {"A) Dance with it", "B) Restart it", "C) Call an exorcist", "D) Feed it cookies"},
            {"A) Coffee", "B) Water", "C) Energy drink", "D) Tears of frustration"},
            {"A) Blame the compiler", "B) Restart the PC", "C) Add more semicolons", "D) Google it"},
            {"A) It looks cool", "B) It saves power", "C) It hides the tears", "D) All of the above"},
            {"A) You win faster internet", "B) You summon the blue screen dragon", "C) Nothing happens", "D) The PC turns into a toaster"}
        };

            char[] answers = { 'C', 'A', 'D', 'D', 'B' };

            Console.WriteLine("\t\t\t Welcome to NAMES Programming Quiz \t\t\t");
            Console.WriteLine("--------------------------------------------");
            Console.WriteLine("Test your Programming Skills and Answer The following Questions");
            Console.WriteLine();

            int score = 0;
            for (int i = 0; i < questions.Length; i++)
            {
                Console.WriteLine();
                Console.WriteLine($"{i + 1}. {questions[i]}");
                for (int j = 0; j < 4; j++)
                {
                    Console.WriteLine(options[i, j]);
                }
                Console.Write("\nChoose your option: ");

                string userIn = Console.ReadLine().ToUpper();
                if (userIn.Length > 0 && userIn[0] == answers[i])
                {
                    score++;
                    Console.WriteLine("YESSSSSSSSSS");
                }
                else
                {
                    Console.WriteLine("NOOOOOOOOOOOOOO");
                }
            }

            Console.WriteLine($"\nYou Got {score} out of 5");
            switch (score)
            {
                case 4:
                case 5:
                    Console.WriteLine("Excellent");
                    break;
                case 2:
                case 3:
                    Console.WriteLine("Good");
                    break;
                default:
                    Console.WriteLine("Try again");
                    break;
            }

            Console.WriteLine("\nPress any key to return to main menu...");
            Console.ReadKey();
        }

        static void InventorySystem()
        {
            Console.Clear();
            string[] products = { "Apple", "Orange", "Milk", "Coffee" };
            int[] quantities = { 2, 3, 4, 10 };

            int userInput = -1;
            while (userInput != 0)
            {
                Console.WriteLine("\nChoose what do you want to do:");
                Console.WriteLine("1. View all products");
                Console.WriteLine("2. Add Stock");
                Console.WriteLine("3. Sell Product");
                Console.WriteLine("4. Check product Quantity");
                Console.WriteLine("0. Return to Main Menu");
                Console.Write("Enter choice: ");

                if (!int.TryParse(Console.ReadLine(), out userInput))
                {
                    Console.WriteLine("Invalid input!");
                    continue;
                }

                switch (userInput)
                {
                    case 1:
                        Console.WriteLine("\nCurrent Inventory:");
                        for (int i = 0; i < products.Length; i++)
                        {
                            Console.WriteLine($"{i + 1}. {products[i]}: {quantities[i]}");
                        }
                        break;

                    case 2:
                        Console.WriteLine("\nChoose the product:");
                        for (int i = 0; i < products.Length; i++)
                        {
                            Console.WriteLine($"{i + 1}. {products[i]}");
                        }
                        int answer = int.Parse(Console.ReadLine()) - 1;

                        if (answer >= 0 && answer < products.Length)
                        {
                            Console.Write("How much you want to add? ");
                            int a = int.Parse(Console.ReadLine());
                            quantities[answer] += a;
                            Console.WriteLine($"Updated quantity of {products[answer]}: {quantities[answer]}");
                        }
                        else
                        {
                            Console.WriteLine("Invalid product choice");
                        }
                        break;

                    case 3:
                        Console.WriteLine("\nChoose the product you want to sell:");
                        for (int i = 0; i < products.Length; i++)
                        {
                            Console.WriteLine($"{i + 1}. {products[i]}");
                        }
                        int sellChoice = int.Parse(Console.ReadLine()) - 1;

                        if (sellChoice >= 0 && sellChoice < products.Length)
                        {
                            Console.Write("How much you want to buy? ");
                            int amount = int.Parse(Console.ReadLine());

                            if (amount <= quantities[sellChoice])
                            {
                                quantities[sellChoice] -= amount;
                                Console.WriteLine($"Sold {amount} of {products[sellChoice]}.");
                                Console.WriteLine($"Remaining quantity: {quantities[sellChoice]}");
                            }
                            else
                            {
                                Console.WriteLine("The quantity is not enough");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid product choice");
                        }
                        break;

                    case 4:
                        Console.WriteLine("\nChoose the product:");
                        for (int i = 0; i < products.Length; i++)
                        {
                            Console.WriteLine($"{i + 1}. {products[i]}");
                        }
                        int checkChoice = int.Parse(Console.ReadLine()) - 1;

                        if (checkChoice >= 0 && checkChoice < products.Length)
                        {
                            Console.WriteLine($"{products[checkChoice]} quantity: {quantities[checkChoice]}");
                        }
                        else
                        {
                            Console.WriteLine("Invalid product choice");
                        }
                        break;

                    case 0:
                        Console.WriteLine("Returning to main menu...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
        }

        static void StudentGradeManagement()
        {
            Console.Clear();
            string[] students = new string[5];
            int StudentCount = 0;
            int[] grades = new int[5];

            int userInput = -1;
            while (userInput != 0)
            {
                Console.WriteLine("\nWhat You Want To do?");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Update Grade");
                Console.WriteLine("3. View All Students and Grades");
                Console.WriteLine("4. Show Average, Highest, and Lowest Grades");
                Console.WriteLine("0. Return to Main Menu");
                Console.Write("Enter choice: ");

                if (!int.TryParse(Console.ReadLine(), out userInput))
                {
                    Console.WriteLine("Invalid input!");
                    continue;
                }

                switch (userInput)
                {
                    case 1:
                        if (StudentCount == 5)
                        {
                            Console.WriteLine("The Class is Full!! Unable to Add More Students");
                        }
                        else
                        {
                            Console.Write("Enter Student Name: ");
                            students[StudentCount] = Console.ReadLine();
                            Console.Write("Enter Student Grade: ");
                            grades[StudentCount] = int.Parse(Console.ReadLine());
                            StudentCount++;
                            Console.WriteLine("Student added successfully!");
                        }
                        break;

                    case 2:
                        if (StudentCount == 0)
                        {
                            Console.WriteLine("No Students Available.");
                        }
                        else
                        {
                            Console.Write("Enter The Student Name Who You Want To Update his Grade: ");
                            string sn = Console.ReadLine();
                            bool found = false;

                            for (int i = 0; i < StudentCount; i++)
                            {
                                if (students[i] == sn)
                                {
                                    Console.Write("Enter The New Grade: ");
                                    grades[i] = int.Parse(Console.ReadLine());
                                    Console.WriteLine("Grade Updated Successfully!");
                                    found = true;
                                    break;
                                }
                            }

                            if (!found)
                            {
                                Console.WriteLine("There is No Student With That Name");
                            }
                        }
                        break;

                    case 3:
                        if (StudentCount == 0)
                        {
                            Console.WriteLine("No Students Available.");
                        }
                        else
                        {
                            Console.WriteLine("\nStudents List:");
                            for (int i = 0; i < StudentCount; i++)
                            {
                                Console.WriteLine($"{i + 1}. Student Name: {students[i]}, Grade: {grades[i]}");
                            }
                        }
                        break;

                    case 4:
                        if (StudentCount == 0)
                        {
                            Console.WriteLine("No Students Available to Calculate Grades.");
                        }
                        else
                        {
                            int total = 0;
                            int highest = grades[0];
                            int lowest = grades[0];

                            for (int i = 0; i < StudentCount; i++)
                            {
                                total += grades[i];
                                if (grades[i] > highest) highest = grades[i];
                                if (grades[i] < lowest) lowest = grades[i];
                            }

                            double average = (double)total / StudentCount;
                            Console.WriteLine($"\nAverage Grade: {average:F2}");
                            Console.WriteLine($"Highest Grade: {highest}");
                            Console.WriteLine($"Lowest Grade: {lowest}");
                        }
                        break;

                    case 0:
                        Console.WriteLine("Returning to main menu...");
                        break;

                    default:
                        Console.WriteLine("Invalid Option. Please Choose Again.");
                        break;
                }
            }
        }

        static void ToDoListApp()
        {
            Console.Clear();
            int numOfTasks = 10;
            string[] tasks = new string[numOfTasks];
            bool[] isCompleted = new bool[numOfTasks];
            int taskCount = 0;

            Console.WriteLine("\t\t\t NoteBook App \t\t\t");
            Console.WriteLine("================================");

            int choice = -1;
            while (choice != 0)
            {
                Console.WriteLine("\nEnter What you Want To Do:");
                Console.WriteLine("1. Add Task");
                Console.WriteLine("2. Delete Task");
                Console.WriteLine("3. Mark Task as Completed");
                Console.WriteLine("4. View Tasks");
                Console.WriteLine("5. Clear Completed Tasks");
                Console.WriteLine("0. Return to Main Menu");
                Console.Write("Enter choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input!");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        if (taskCount >= numOfTasks)
                        {
                            Console.WriteLine("Task list is full!");
                        }
                        else
                        {
                            Console.Write("Enter task description: ");
                            string taskDesc = Console.ReadLine();
                            tasks[taskCount] = taskDesc;
                            isCompleted[taskCount] = false;
                            taskCount++;
                            Console.WriteLine("Task added successfully.");
                        }
                        break;

                    case 2:
                        if (taskCount == 0)
                        {
                            Console.WriteLine("No tasks available.");
                            break;
                        }

                        Console.WriteLine("\nTasks:");
                        for (int i = 0; i < taskCount; i++)
                        {
                            string status = isCompleted[i] ? "[Completed]" : "[Pending]";
                            Console.WriteLine($"{i + 1}. {tasks[i]} {status}");
                        }

                        Console.Write("Enter the task number to delete: ");
                        if (int.TryParse(Console.ReadLine(), out int delTaskNum) && delTaskNum >= 1 && delTaskNum <= taskCount)
                        {
                            for (int i = delTaskNum - 1; i < taskCount - 1; i++)
                            {
                                tasks[i] = tasks[i + 1];
                                isCompleted[i] = isCompleted[i + 1];
                            }
                            taskCount--;
                            Console.WriteLine("Task deleted successfully.");
                        }
                        else
                        {
                            Console.WriteLine("Invalid task number.");
                        }
                        break;

                    case 3:
                        if (taskCount == 0)
                        {
                            Console.WriteLine("No tasks available.");
                            break;
                        }

                        Console.WriteLine("\nTasks:");
                        for (int i = 0; i < taskCount; i++)
                        {
                            string status = isCompleted[i] ? "[Completed]" : "[Pending]";
                            Console.WriteLine($"{i + 1}. {tasks[i]} {status}");
                        }

                        Console.Write("Enter the task number to mark as completed: ");
                        if (int.TryParse(Console.ReadLine(), out int taskNum) && taskNum >= 1 && taskNum <= taskCount)
                        {
                            isCompleted[taskNum - 1] = true;
                            Console.WriteLine("Task marked as completed.");
                        }
                        else
                        {
                            Console.WriteLine("Invalid task number.");
                        }
                        break;

                    case 4:
                        if (taskCount == 0)
                        {
                            Console.WriteLine("No tasks available.");
                        }
                        else
                        {
                            Console.WriteLine("\nTasks:");
                            for (int i = 0; i < taskCount; i++)
                            {
                                string status = isCompleted[i] ? "[Completed]" : "[Pending]";
                                Console.WriteLine($"{i + 1}. {tasks[i]} {status}");
                            }
                        }
                        break;

                    case 5:
                        int clearedCount = 0;
                        for (int i = taskCount - 1; i >= 0; i--)
                        {
                            if (isCompleted[i])
                            {
                                for (int j = i; j < taskCount - 1; j++)
                                {
                                    tasks[j] = tasks[j + 1];
                                    isCompleted[j] = isCompleted[j + 1];
                                }
                                taskCount--;
                                clearedCount++;
                            }
                        }
                        Console.WriteLine($"Cleared {clearedCount} completed task(s).");
                        break;

                    case 0:
                        Console.WriteLine("Returning to main menu...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
        }

        static void LibrarySystem()
        {
            Console.Clear();
            string[] books = { "Book A", "Book B", "Book C", "Book D" };
            bool[] isBorrowed = new bool[4];

            Console.WriteLine("\t\t\tLibrary Book Borrowing\t\t\t");
            Console.WriteLine("===============================");

            int choice = -1;
            while (choice != 0)
            {
                Console.WriteLine("\n1. View Books");
                Console.WriteLine("2. Borrow Book");
                Console.WriteLine("3. Return Book");
                Console.WriteLine("4. Check Availability");
                Console.WriteLine("0. Return to Main Menu");
                Console.Write("Enter choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input!");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("\nAvailable Books:");
                        for (int i = 0; i < books.Length; i++)
                        {
                            string status = isBorrowed[i] ? " (Borrowed)" : " (Available)";
                            Console.WriteLine($"{i + 1}. {books[i]}{status}");
                        }
                        break;

                    case 2:
                        Console.WriteLine("\nBooks:");
                        for (int i = 0; i < books.Length; i++)
                        {
                            Console.WriteLine($"{i + 1}. {books[i]}");
                        }
                        Console.Write("Enter the book number to borrow: ");
                        int borrowChoice = int.Parse(Console.ReadLine()) - 1;

                        if (borrowChoice >= 0 && borrowChoice < books.Length)
                        {
                            if (!isBorrowed[borrowChoice])
                            {
                                isBorrowed[borrowChoice] = true;
                                Console.WriteLine($"You have borrowed {books[borrowChoice]}.");
                            }
                            else
                            {
                                Console.WriteLine("Sorry, this book is already borrowed.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid book choice.");
                        }
                        break;

                    case 3:
                        Console.WriteLine("\nBooks:");
                        for (int i = 0; i < books.Length; i++)
                        {
                            Console.WriteLine($"{i + 1}. {books[i]}");
                        }
                        Console.Write("Enter the book number to return: ");
                        int returnChoice = int.Parse(Console.ReadLine()) - 1;

                        if (returnChoice >= 0 && returnChoice < books.Length)
                        {
                            if (isBorrowed[returnChoice])
                            {
                                isBorrowed[returnChoice] = false;
                                Console.WriteLine($"You have returned {books[returnChoice]}.");
                            }
                            else
                            {
                                Console.WriteLine("This book was not borrowed.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid book choice.");
                        }
                        break;

                    case 4:
                        Console.WriteLine("\nBooks:");
                        for (int i = 0; i < books.Length; i++)
                        {
                            Console.WriteLine($"{i + 1}. {books[i]}");
                        }
                        Console.Write("Enter the book number to check availability: ");
                        int checkChoice = int.Parse(Console.ReadLine()) - 1;

                        if (checkChoice >= 0 && checkChoice < books.Length)
                        {
                            if (!isBorrowed[checkChoice])
                            {
                                Console.WriteLine($"{books[checkChoice]} is available.");
                            }
                            else
                            {
                                Console.WriteLine($"{books[checkChoice]} is currently borrowed.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid book choice.");
                        }
                        break;

                    case 0:
                        Console.WriteLine("Returning to main menu...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
        }

        static void ParkingLotSystem()
        {
            Console.Clear();
            string[] slots = new string[10];

            Console.WriteLine("\t\t\t Parking Lot System \t\t\t");
            Console.WriteLine("=================================");

            int choice = -1;
            while (choice != 0)
            {
                Console.WriteLine("\n1. Park a Car");
                Console.WriteLine("2. Remove a Car");
                Console.WriteLine("3. View all Slots");
                Console.WriteLine("4. Search for a Car");
                Console.WriteLine("0. Return to Main Menu");
                Console.Write("Enter choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input!");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        Console.Write("Enter Car License Plate to Park: ");
                        string licensePlate = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(licensePlate))
                        {
                            Console.WriteLine("Invalid License Plate.");
                            break;
                        }

                        bool duplicate = false;
                        for (int i = 0; i < slots.Length; i++)
                        {
                            if (slots[i] == licensePlate)
                            {
                                Console.WriteLine("Car with this License Plate is Already Parked.");
                                duplicate = true;
                                break;
                            }
                        }

                        if (!duplicate)
                        {
                            bool parked = false;
                            for (int i = 0; i < slots.Length; i++)
                            {
                                if (slots[i] == null)
                                {
                                    slots[i] = licensePlate;
                                    Console.WriteLine($"Car {licensePlate} parked in slot {i + 1}.");
                                    parked = true;
                                    break;
                                }
                            }

                            if (!parked)
                            {
                                Console.WriteLine("Parking Lot is Full!");
                            }
                        }
                        break;

                    case 2:
                        Console.Write("Enter Car License Plate to Remove: ");
                        licensePlate = Console.ReadLine();
                        bool removed = false;

                        for (int i = 0; i < slots.Length; i++)
                        {
                            if (slots[i] == licensePlate)
                            {
                                slots[i] = null;
                                Console.WriteLine($"Car {licensePlate} removed from slot {i + 1}.");
                                removed = true;
                                break;
                            }
                        }

                        if (!removed)
                        {
                            Console.WriteLine("Car Not Found in the Parking Lot.");
                        }
                        break;

                    case 3:
                        Console.WriteLine("\nParking Lot Slots:");
                        for (int i = 0; i < slots.Length; i++)
                        {
                            string status = slots[i] != null ? slots[i] : "Empty";
                            Console.WriteLine($"Slot {i + 1}: {status}");
                        }
                        break;

                    case 4:
                        Console.Write("Enter Car License Plate to Search: ");
                        licensePlate = Console.ReadLine();
                        bool found = false;

                        for (int i = 0; i < slots.Length; i++)
                        {
                            if (slots[i] == licensePlate)
                            {
                                Console.WriteLine($"Car {licensePlate} is parked in slot {i + 1}.");
                                found = true;
                                break;
                            }
                        }

                        if (!found)
                        {
                            Console.WriteLine("Car Not Found in the Parking Lot.");
                        }
                        break;

                    case 0:
                        Console.WriteLine("Returning to main menu...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
        }
    }
}
