namespace Task_1
{
    delegate double MathOperation(double a, double b);

    class Program
    {
        static double Add(double a, double b) => a + b;
        static double Subtract(double a, double b) => a - b;
        static double Multiply(double a, double b) => a * b;
        static double Divide(double a, double b) => a / b;

        static void Main()
        {
           
            MathOperation op;

       
            op = Add;
            Console.WriteLine($"Add: {op(10, 3)}");

            op = Subtract;
            Console.WriteLine($"Subtract: {op(10, 3)}");  

            op = Multiply;
            Console.WriteLine($"Multiply: {op(10, 3)}");  

            op = Divide;
            Console.WriteLine($"Divide: {op(10, 3)}");    
        }
    }
}
