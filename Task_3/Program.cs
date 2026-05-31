namespace Task_3
{
    delegate bool FilterPredicate(int number);

    class Program
    {
        static bool IsEven(int n) => n % 2 == 0;
        static bool IsGreaterThan5(int n) => n > 5;

        static void FilterArray(int[] numbers, FilterPredicate predicate)
        {
            foreach (int n in numbers)
            {
                if (predicate(n))
                    Console.Write(n + " ");
            }
            Console.WriteLine();
        }

        static void Main()
        {
            int[] nums = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            Console.Write("Парні: ");
            FilterArray(nums, IsEven);

            Console.Write("Більше 5: ");
            FilterArray(nums, IsGreaterThan5);

            Console.Write("Непарні: ");
            FilterArray(nums, n => n % 2 != 0);
        }
    }
}
