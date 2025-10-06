using System;
namespace prjConCsConditions
{
	public static class ExoRevenuQuebec
	{
		public static void RevenuQuebec()
		{
			string name, title;
			char gender, mar;
			double sal, ded, ben, rev;
            Int16 child;

            Console.WriteLine("\tREVENU-QUEBEC");
            Console.WriteLine("\t- - - - - - -");

            Console.Write("Enter your name: ");
            name = Console.ReadLine();

            Console.Write("Select your gender (m/f): ");
            gender = Convert.ToChar(Console.ReadLine());

            Console.Write("Enter your annual salary: ");
            sal = Convert.ToDouble(Console.ReadLine());

            Console.Write("Are you married (y/n): ");
            mar = Convert.ToChar(Console.ReadLine());

            Console.Write("How many children you have: ");
            child = Convert.ToInt16(Console.ReadLine());

            if (gender == 'm' || gender == 'M')
            {
                title = "Sir ";
            }
            else
            {
                title = "Miss ";
            }


            if (mar == 'y' && gender == 'm')
            {
                ded = -(0.40 * sal);
            }
            else if (mar == 'y' && gender == 'f')
            {
                ded = -(0.30 * sal);
            }
            else if (mar == 'n' && gender == 'm')
            {
                ded = -(0.50 * sal);
            }
            else
            {
                ded = -(0.40 * sal);
            }


            if (gender == 'F' || gender == 'f' && child <= 10)
            {
                ben = 5000 * child;
            }
            else
            {
                ben = 0;
            }

            rev = sal + ded + ben;

            Console.WriteLine("Thanks,");
            Console.WriteLine(title + name + ",");
            Console.WriteLine("This is the calculation of your deductions");
            Console.WriteLine("Salary\t\t" + sal);
            Console.WriteLine("Deductions\t" + ded);
            Console.WriteLine("Benefits\t" + ben);
            Console.WriteLine("----------------------");
            Console.WriteLine("Revenue\t\t" + rev);
        }
	}
}

