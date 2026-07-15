namespace SumOfAnArrayElements
{
    class Program
    {
        static void Main()
        {
            // User Input how many numbers to put in the list
            Console.Write("Input the number of elements to be stored in the array :");
            int totalElements = Convert.ToInt32(Console.ReadLine());

            // Array Element Place Holder
            int[] numbers = new int[totalElements];

            // User Input
            Console.WriteLine($"Input {totalElements} elements in the array :");
            for (int i = 0; i < totalElements; i++)
            {
                Console.Write($"element - {i} : ");
                numbers[i] = Convert.ToInt32(Console.ReadLine());
            }

            // Start the sum at 0
            int sum = 0;

            // Foreach loop to look at each element 
            foreach (int num in numbers)
            {
                // Add the current number to the total sum
                sum = sum + num;
            }

            // Show the results
            Console.WriteLine($"Sum of all elements stored in the array is : {sum}");
        }
    }

}