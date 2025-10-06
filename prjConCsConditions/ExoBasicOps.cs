using System;
namespace prjConCsConditions
{
	public static class ExoBasicOps
	{
		//exo 1: calculator
		public static void BasicCalculator()
		{
            //variables declaration
            Single val1, val2, result;
            Console.WriteLine("\tBASIC CALCULATOR");
            Console.WriteLine("\t- - - - - - - - ");
            Console.Write("Enter value 1: ");
            val1 = Convert.ToSingle(Console.ReadLine());
            Console.Write("Enter value 2: ");
            val2 = Convert.ToSingle(Console.ReadLine());
            result = val1 + val2;
            Console.WriteLine("Addition of " + val1 + " and " + val2 + " equal " + result);
            result = val1 - val2;
            Console.WriteLine("Subtraction of " + val1 + " by " + val2 + " equal " + result);
            result = val1 * val2;
            Console.WriteLine("Multiplication of " + val1 + " by " + val2 + " equal " + result);
            result = val1 / val2;
            Console.WriteLine("Division of " + val1 + " by " + val2 + " equal " + result);
            result = val1 % val2;
            Console.WriteLine("Modulo of " + val1 + " by " + val2 + " equal " + result);
        }

        //exo 2: Salary calculator
        public static void SalaryCalculation()
        {
            Console.WriteLine("\t\tMC-DONALD");
            Console.WriteLine("\tEmployee Salary Calculation");
            Console.WriteLine("\t- - - - - - - - - - - - - - ");
        }

    }
}

