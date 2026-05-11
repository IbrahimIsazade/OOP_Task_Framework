using System.Numerics;

namespace OOP_Console_Cs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SequenceCalculator calculator = new SequenceCalculator();

            // TASK 1: Single Number Test
            Console.WriteLine("Part 1: Single Number Test");
            BigInteger testNum = 10;

            SequenceResult singleResult = calculator.CalculateCollatz(testNum, printSequence: true);

            Console.WriteLine($"\nTotal steps (iterations): {singleResult.Iterations}");
            Console.WriteLine($"Highest number reached: {singleResult.MaxValue}\n");


            // TASK 2: Range of Numbers Test
            Console.WriteLine("Part 2: Number Range Test");
            Console.Write("Enter the starting number: ");
            string startInput = Console.ReadLine();

            Console.Write("Enter the finishing number: ");
            string finishInput = Console.ReadLine();

            // Try to parse
            if (BigInteger.TryParse(startInput, out BigInteger start) &&
                BigInteger.TryParse(finishInput, out BigInteger finish))
            {
                if (start > finish)
                {
                    Console.WriteLine("Error: The start number must be less than or equal to the finish number.");
                    return;
                }
                
                BigInteger difference = finish - start;
                if (difference > 100000)
                {
                    Console.WriteLine("\nWarning: That is a massive range! Processing millions of numbers will take time.");
                }

                // Store results in array
                List<SequenceResult> rangeResults = calculator.CalculateRange(start, finish);

                Console.WriteLine("\nRange Results");
                Console.WriteLine(String.Format("{0,-15} | {1,-35} | {2,-15}", "Number", "Max Value", "Iterations"));
                Console.WriteLine(new string('-', 70));

                foreach (SequenceResult res in rangeResults)
                {
                    // Formatting
                    Console.WriteLine(String.Format("{0,-15} | {1,-35} | {2,-15}",
                        res.StartingNumber,
                        res.MaxValue,
                        res.Iterations));
                }
            }
            else
            {
                Console.WriteLine("Invalid input");
            }

            Console.ReadLine();
        }
    }
}
