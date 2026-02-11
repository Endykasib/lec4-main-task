namespace Lec4_tasks_required
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //if & else question
            Console.WriteLine("Student Attendence");
            Console.WriteLine("Enter the number of attendence days:");
            int attendencedays= int.Parse(Console.ReadLine());
            if (attendencedays>=20)
            { Console.WriteLine("Excellent Attendence"); }
            else if (attendencedays >= 10 && attendencedays <= 19)
            { Console.WriteLine("Eligible"); }
            else if(attendencedays <10)
            { Console.WriteLine("Not Eligible"); }

            // switch question
            Console.WriteLine("Menu Choice");
            int menu = int.Parse(Console.ReadLine());
            switch (menu)
            {
                case 1:
                    Console.WriteLine("Add Item");
                    break;
                case 2:
                    Console.WriteLine("Delete Item");
                    break;
                case 3:
                    Console.WriteLine("Update Item");
                    break;
                case 4:
                    Console.WriteLine("Exit");
                    break;

                default:

                    Console.WriteLine("Invalid Choice");
                    break;

            }







        }
    }
}
