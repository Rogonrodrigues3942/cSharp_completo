namespace DateTimeOperationsClass92
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Class #92 - DateTime Operations\n\n");

            //Object DateTime
            DateTime d = new DateTime(2001, 8, 15, 13, 45, 58, 275);
            Console.WriteLine(d);

            //DateTime Operations
            DateTime d1 = d.AddHours(2);
            DateTime d2 = d.AddMinutes(23);

            //DateTime Operations
            Console.WriteLine($"AddHours:  {d1}");
            Console.WriteLine($"AddMinutes:  {d2}");

            //Bank slip
            Console.WriteLine("\n\nHandle Bank Slip");
            DateTime createBankSlip = DateTime.Now;
            DateTime dueBankSlip = createBankSlip.AddDays(7);

            //Bank slip output
            Console.WriteLine($"\nCreating Bank Slip: {createBankSlip}");
            Console.WriteLine($"Due Bank Slip: {dueBankSlip}");
            Console.WriteLine($"\n");

            //Subtraction between date
            DateTime d3 = new DateTime(2026, 12, 20, 19, 30, 15);
            DateTime d4 = DateTime.Now;
            TimeSpan difference = d4.Subtract(d3);

            //Subtraction between date - outputs
            Console.WriteLine($"Previous date: {d3}");
            Console.WriteLine($"Now: {d4}");
            Console.WriteLine($"Sutract: {difference}");


        }
    }
}
