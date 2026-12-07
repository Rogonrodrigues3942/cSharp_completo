namespace SwitchCase
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Class # 87 - Switch Case.\n\n");

            //Inserting data to select week day
            Console.Write("Type integer in range 1-7  to show week day:  ");
            int number = int.Parse(Console.ReadLine());

            //Checking number to week day.
            string weekDay;

            switch (number)
            {
                case 1:
                    weekDay = "Sunday";
                    break;
                case 2:
                    weekDay = "Monday";
                    break;
                case 3:
                    weekDay = "Tuesday";
                    break;
                case 4:
                    weekDay = "Wednesday";
                    break;
                case 5:
                    weekDay = "Thursday";
                    break;
                case 6:
                    weekDay = "Friday";
                    break;
                case 7:
                    weekDay = "Saturday";
                    break;
                default:
                    weekDay = "Invalid number";
                    break;

            }

            Console.WriteLine($"Day: {weekDay}");

        }
    }
}
