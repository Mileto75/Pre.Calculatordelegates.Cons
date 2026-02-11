using Pre.Calculator.Cons.Classes;

namespace Pre.Calculator.Cons
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Delegate Calculator!");
            //declare a calculator
            var calculator = new Calculation();
            //assign method to delegate type property
            calculator.OnCalculate = Sum;
            //multicasten = add other methods to delegate type property
            calculator.OnCalculate += Subtract;
            calculator.OnCalculate += Divide;
            calculator.OnCalculate += Multiply;
            //call delegate invoke => Calculate method
            //Call all the methods in the InvokationList
            var results = new List<double>();
            foreach (var method in calculator.OnCalculate.GetInvocationList())
            {
                //call the method
                //cast to Delegate type
                Console.WriteLine(method);
                results.Add( ((CalculationDelegate)method)(4, 5));
            }
            //var result = calculator.Calculate(4, 5);
            //foreach (var result in results)
            //{
            //    Console.WriteLine(result);
            //}
            //Console.WriteLine($"Result: {result}");
            //use anonymous method
            calculator.OnCalculate = delegate (double a, double b) { return a + b; };
            //anonymous method to lambda
            calculator.OnCalculate = ( a, b) =>  a + b; // syntactic sugar
            Console.WriteLine(calculator.Calculate(5,6));
            //on the fly complex calculation
            //power 
            calculator.OnCalculate = (a, b) => Math.Pow(5,6);
            Console.WriteLine(calculator.Calculate(5, 6));
            //calculate vat
            calculator.OnCalculate = (a, b) => a * (1 + (b / 100));
            Console.WriteLine(calculator.Calculate(100,21));
        }
        //named methods
        private static double Sum(double a,double b)
        {
            //Console.WriteLine($"Sum = {a + b}");
            return a + b;
        }
        private static double Subtract(double a,double b)
        {
            //Console.WriteLine($"Subtract = {a - b}");
            return a - b;
        }
        private static double Divide(double a,double b)
        {
            //Console.WriteLine($"Divide = {a / b}");
            return a / b;
        }
        private static double Multiply(double a,double b)
        {
            //Console.WriteLine($"Multiply = {a * b}");
            return a * b;
        }
    }
}
