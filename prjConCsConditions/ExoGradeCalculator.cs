using System;
namespace prjConCsConditions
{
	public static class ExoGradeCalculator
	{
		public static void NumToAlpha()
		{
			//exo 1: numeric to alphabetical
			string name, title, alpha, result = "Pass";
			char gnd;
			Single num;

			Console.WriteLine("\tLASALLE COLLEGE");
            Console.WriteLine("\t- - - - - - - -");

			Console.Write("Enter your name: ");
			name = Console.ReadLine();

			Console.Write("Select your gender: (m/f): ");
			gnd = Convert.ToChar(Console.ReadLine());

			Console.Write("Enter your numeric grade (/100): ");
			num = Convert.ToSingle(Console.ReadLine());

			Console.WriteLine("Thanks,");
			if (gnd == 'F' | gnd == 'f')
			{ title = "Miss "; }
			else if (gnd == 'M' | gnd == 'm')
			{ title = "Sir "; }
			else
			{ title = "Miss or Sir "; }
			if (num >= 90 && num <= 100)
			{
				alpha = "A";
			}
			else if (num >= 80 && num < 90)
			{
				alpha = "B";
            }
			else if (num >= 70 && num < 80)
			{
				alpha = "C";
            }
			else if (num >= 60 && num < 70)
			{
				alpha = "D";
            }
			else if (num >= 0 && num < 60)
			{
				alpha = "E";
				result = "Fail";
            }
			else
			{
				alpha = "Invalid";
                result = "Fail";
            }
			Console.WriteLine(title + name + ",\nYour corresponding alphabetical grade for " + num + " is " + alpha + "\nAs a result: you " + result);
        }


		public static void AlphaToNum()
		{
			//exo 2: alphabetical to numeric
			string name, title, num, result = "Pass";
			char gnd, alpha;
            Console.WriteLine("\tLASALLE COLLEGE");
            Console.WriteLine("\t- - - - - - - -");
            Console.Write("Enter your name: ");
            name = Console.ReadLine();
            Console.Write("Select your gender (m/f): ");
            gnd = Convert.ToChar(Console.ReadLine());
			Console.Write("Enter your alpha grade (A to E): ");
			alpha = Convert.ToChar(Console.ReadLine());
			//if (gnd == 'F' | gnd == 'f')
			//{ title = "Miss "; }
			//else if (gnd == 'M' | gnd == 'm')
			//{ title = "Sir "; }
			//else
			//{ title = "Miss or Sir "; }
			switch (gnd)
			{
				case 'M':
				case 'm':
					title = "Sir ";
					break;
				case 'F':
				case 'f':
					title = "Miss ";
					break;
				default:
					title = "Miss or Sir ";
					break;
			}
			//if (alpha == 'A' | alpha == 'a')
			//{
			//	num = "90 to 100";
			//         }
			//else if (alpha == 'B' | alpha == 'b')
			//{
			//	num = "80 to 89";
			//         }
			//         else if (alpha == 'C' | alpha == 'c')
			//         {
			//             num = "70 to 79";
			//         }
			//         else if (alpha == 'D' | alpha == 'd')
			//         {
			//             num = "60 to 69";
			//         }
			//         else if (alpha == 'E' | alpha == 'e')
			//         {
			//             num = "0 to 59";
			//	result = "Fail";
			//         }
			//         else
			//         {
			//             num = "Invalid";
			//	result = "Fail";
			//         }
			switch (alpha)
			{
				case 'A':
				case 'a':
					num = "90 to 100";
					break;
				case 'B':
				case 'b':
                    num = "80 to 89";
					break;
				case 'C':
				case 'c':
                    num = "70 to 79";
					break;
				case 'D':
				case 'd':
                    num = "60 to 69";
					break;
				case 'E':
				case 'e':
                    num = "0 to 59";
					result = "Fail";
					break;
				default:
                    num = "Invalid";
					result = "Fail";
					break;
			}
            Console.WriteLine("Thanks,\n" + title + name + ",\nYour corresponding numeric grade for " + alpha + " is " + num + "\nAs a result: you " + result);
        }

		public static void GradingEvaluation()
		{
			string name, title, result;
			char gender;
			double mid, fin, prj, abs, toav, exav;

            Console.WriteLine("\tLASALLE COLLEGE");
            Console.WriteLine("\t- - - - - - - -");
            Console.Write("Enter your name: ");
            name = Console.ReadLine();
            Console.Write("Enter your gender (m/f): ");
            gender = Convert.ToChar(Console.ReadLine());
			Console.WriteLine("Enter your following grades");
			Console.Write("\tMidTerm Exam (20%): ");
			mid = Convert.ToDouble(Console.ReadLine());
			Console.Write("\tFinal Exam (40%): ");
			fin = Convert.ToDouble(Console.ReadLine());
            Console.Write("\tProjects Average (40%): ");
			prj = Convert.ToDouble(Console.ReadLine());
			Console.Write("Enter number of absenteeism (hours): ");
			abs = Convert.ToDouble(Console.ReadLine());
			exav = (mid + fin) / 2;
            toav = (mid * 0.2) + (fin * 0.4) + (prj * 0.4);
            if (gender == 'F' | gender == 'f')
            { title = "Miss "; }
            else if (gender == 'M' | gender == 'm')
            { title = "Sir "; }
            else
            { title = "Miss or Sir "; }
			if (exav >= 60 && toav >= 60 && abs <= 10)
			{
				result = "PASS";
			}
			else
			{
				result = "FAIL";
			}
			Console.Write("Thanks,\n" + title + name + ",\nYour finale average is " + toav + "\nYou " + result + " the course.");
        }
		public static void Main(string[] args)
		{
			Console.Write("Enter value 1: ");
			Int16 val1 = Convert.ToInt16(Console.ReadLine());
			Console.Write("Enter value 2: ");
			Int16 val2 = Convert.ToInt16(Console.ReadLine());
			Console.Write("Enter value 3: ");
			Int16 val3 = Convert.ToInt16(Console.ReadLine());
			Int16 max = (val1 > val2) ? ((val1 > val3) ? val1 : val3) : ((val2 > val3) ? val2 : val3);
			Console.WriteLine("The max is " + max);
		}
        

    }
}


