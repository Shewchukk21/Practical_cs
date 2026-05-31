namespace Task_4
{
    class Program
    {
        static double Add(double a, double b) => a + b;
        static double Subtract(double a, double b) => a - b;
        static double Multiply(double a, double b) => a * b;
        static double Divide(double a, double b) => a / b;

        static void Main()
        {
           
            Func<double, double, double> op;

            op = Add; Console.WriteLine($"Add: {op(10, 3)}");
            op = Subtract; Console.WriteLine($"Sub: {op(10, 3)}");
            op = Multiply; Console.WriteLine($"Mul: {op(10, 3)}");
            op = Divide; Console.WriteLine($"Div: {op(10, 3)}");

            
            var students = new List<string>
        {
            "Anna", "Bohdan", "Andriy", "Olena", "Artem"
        };

      
            List<string> filtered = students.FindAll(name => name.StartsWith("A"));
            Console.WriteLine("Імена на A: " + string.Join(", ", filtered));
        }
    }
}