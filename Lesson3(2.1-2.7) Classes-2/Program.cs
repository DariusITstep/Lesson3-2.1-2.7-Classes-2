namespace Lesson3_2._1_2._7__Classes_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // TASK 1
            Console.WriteLine("\nTASK 1");

            Methods.printSquare(5, "X");

            // TASK 2
            Console.WriteLine("\nTASK 2");

            string tInput = "123454321";
            Console.WriteLine($"Number {tInput} is {(Methods.isPalindrome(tInput) ? "Polindrom" : "Not polindrom")}");

            // TASK 3
            Console.WriteLine("\nTASK 3");

            int[] arrInt1 = { 1, 2, 3, 4, 5 };
            int[] arrInt2 = { 1, 3, 5 };
            int[] arrInt3 = Methods.deleteElements(arrInt1, arrInt2);

            Console.Write($"Arr1: ");
            foreach (int i in arrInt1) Console.Write(i + " ");

            Console.Write($"\nArr2: ");
            foreach (int i in arrInt2) Console.Write(i + " ");

            Console.Write($"\nResult: ");
            foreach (int i in arrInt3) Console.Write(i + " ");

            // TASK 4
            Console.WriteLine("\n\nTASK 4");

            WebSite Web1 = new WebSite("Education inc.");
            Web1.print();

            // TASK 5
            Console.WriteLine("\nTASK 5");

            Magazine Mag1 = new Magazine("Student list");
            Mag1.print();

            // TASK 6
            Console.WriteLine("\nTASK 6");

            Shop Shop1 = new Shop("Dream comp");
            Shop1.print();

            // TASK 7
            Console.WriteLine("\nTASK 7");

            Tank T1 = new Tank();
            T1.print();

            Tank T2 = new Tank(4500.500, "Gas");
            T2.print();

            Tank T3 = new Tank(4000.250, 2000.300, "Dizel");
            T3.print();

            Console.WriteLine($"Tanks tanks count: {Tank.Count}");
            Console.WriteLine($"Total tanks value: {Tank.TotalMaxVal}");
            Console.WriteLine($"Total tanks used value: {Tank.TotalCurVal}");            
        }
    }
}

