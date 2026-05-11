using System.Numerics;

namespace OOP_Console_Cs
{
    public class SequenceResult
    {
        public BigInteger StartingNumber { get; set; }
        public BigInteger MaxValue { get; set; }
        public int Iterations { get; set; }
    }

    public class SequenceCalculator
    {
        public SequenceResult CalculateCollatz(BigInteger number, bool printSequence = false)
        {
            BigInteger current = number;
            BigInteger maxVal = number;
            int iterations = 0;

            if (printSequence)
            {
                Console.Write($"Sequence for {number}: {current} ");
            }

            while (current > 1)
            {
                if (current % 2 == 0) // If even, divide by 2
                {
                    current /= 2;
                }
                else // If odd, multiply by 3 and add 1
                {
                    current = (current * 3) + 1;
                }

                // Check for a new max value
                if (current > maxVal)
                {
                    maxVal = current;
                }

                iterations++;

                if (printSequence)
                {
                    Console.Write($"{current} ");
                }
            }

            if (printSequence)
            {
                Console.WriteLine();
            }

            return new SequenceResult
            {
                StartingNumber = number,
                MaxValue = maxVal,
                Iterations = iterations
            };
        }

        public List<SequenceResult> CalculateRange(BigInteger start, BigInteger end)
        {
            List<SequenceResult> results = new List<SequenceResult>();

            for (BigInteger i = start; i <= end; i++)
            {
                // Pass false to avoid spamming console with big sequence
                results.Add(CalculateCollatz(i, printSequence: false));
            }

            return results;
        }
    }
}
