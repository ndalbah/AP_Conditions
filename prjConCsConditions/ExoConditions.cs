using System;
namespace prjConCsConditions
{
	public static class ExoConditions
	{
        public static void ConditionCalculator()
        {
            //variables declaration
            Single val1, val2, result;
            char op;
            Console.WriteLine("\tCALCULATOR CONDITIONAL");
            Console.WriteLine("\t- - - - - -  - - - - - ");
            Console.Write("Enter value 1: ");
            val1 = Convert.ToSingle(Console.ReadLine());
            Console.Write("Enter value 2: ");
            val2 = Convert.ToSingle(Console.ReadLine());
            Console.Write("Select operator (+,-,*,/,%): ");
            op = Convert.ToChar(Console.ReadLine());

            if (op == '+')
            {
                result = val1 + val2;
                Console.WriteLine("Addition of " + val1 + " and " + val2 + " equal " + result);
            }
           else if (op == '-')
            {
                result = val1 - val2;
                Console.WriteLine("Subtraction of " + val1 + " by " + val2 + " equal " + result);
            }
            else if (op == '*')
            {
                result = val1 * val2;
                Console.WriteLine("Multiplication of " + val1 + " by " + val2 + " equal " + result);
            }
            else if (op == '/')
            {
                result = val1 / val2;
                Console.WriteLine("Division of " + val1 + " by " + val2 + " equal " + result);
            }
            else if (op == '%')
            {
                result = val1 % val2;
                Console.WriteLine("Modulo of " + val1 + " by " + val2 + " equal " + result);
            }
            else
            {
                    Console.WriteLine("Invalid Operator");
            }
            
        }
    }
}

