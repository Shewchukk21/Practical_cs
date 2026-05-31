namespace Task_6
{
    delegate bool Validator(string input);

    class Program
    {
        // Метод повертає делегат який перевіряє, чи довжина рядка не менша за minLength
        static Validator GetValidator(int minLength)
        {
            return text => text.Length >= minLength;
        }

        static void Main()
        {
            Validator passwordValidator = GetValidator(8);
            Validator loginValidator = GetValidator(3);

            string[] testValues = { "ab", "abc", "hello", "mypassword" };

            foreach (string val in testValues)
            {
                Console.WriteLine($"\"{val}\":");
                Console.WriteLine($"  Логін (мін 3): {loginValidator(val)}");
                Console.WriteLine($"  Пароль (мін 8): {passwordValidator(val)}");
            }
        }
    }
}
