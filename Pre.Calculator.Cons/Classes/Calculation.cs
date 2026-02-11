using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pre.Calculator.Cons.Classes
{
    //define delegate
    //public delegate void CalculationDelegate(double a, double b);
    public delegate double CalculationDelegate(double a, double b);
    internal class Calculation
    {
        //declare delegate type property
        public CalculationDelegate OnCalculate { get; set; }

        //define a method that calls the delegate
        public double Calculate(double a, double b)
        {
            //invoke the delegate method(s)
            return OnCalculate.Invoke(a, b);
        }
    }
}
