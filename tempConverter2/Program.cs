using System;
using System.Threading.Tasks.Dataflow;

namespace tempConverter2
{
    class temps
    {
        public static void Main(string[] args)
        {
            int intNumToConvert, intCelsius = 0, intfahrenheit = 0;
            double dblNumToConvert, dblCelsius = 0, dblfahrenheit = 0;
            bool stop = false;
            do
            {
                try
                {
                    intNumToConvert = 0;
                    dblNumToConvert = 0;

                    Console.WriteLine("Enter the temp you want converted");
                    var numberToConvert = Console.ReadLine();
                    while (!int.TryParse(numberToConvert, out intNumToConvert) && !double.TryParse(numberToConvert, out dblNumToConvert))
                    {
                        Console.WriteLine("You must enter a valid number, please try again");
                        numberToConvert = Console.ReadLine();
                    }
                    if (intNumToConvert > 0)
                    {
                        convertTemp(intNumToConvert, ref intCelsius, ref intfahrenheit);
                        Console.WriteLine($"{intNumToConvert} degrees Celsius converted to fahrenheit is {intfahrenheit}");
                        Console.WriteLine($"{intNumToConvert} degrees Fahrenheit converted to celsius is {intCelsius}");
                        intCelsius = 0;
                        intfahrenheit = 0;
                    }
                    else
                    {
                        convertTemp(dblNumToConvert, ref dblCelsius, ref dblfahrenheit);
                        Console.WriteLine($"{dblNumToConvert} degrees Celsius converted to fahrenheit is {dblfahrenheit}");
                        Console.WriteLine($"{dblNumToConvert} degrees Fahrenheit converted to celsius is {dblCelsius}");
                        dblCelsius = 0;
                        dblfahrenheit = 0;
                    }
                }
                catch (FormatException e)
                {
                    Console.WriteLine("You need to enter a number");
                    Console.WriteLine(e.Message);
                }
                catch (OverflowException e)
                {
                    Console.WriteLine("The number you entered is too big");
                    Console.WriteLine(e.Message);
                }
                catch (Exception e)
                {
                    Console.WriteLine("An error occurred, please try again.");
                    Console.WriteLine(e.Message);
                }
                finally
                {
                    Console.WriteLine("Do you want to convert another temp? Y for yes, any key for no");
                    char more;
                    while (!char.TryParse(Console.ReadLine(), out more))
                    {
                        Console.WriteLine("Pleaase enter a valid character, try again...");
                    }
                    if (Char.ToLower(more) != 'y')
                        stop = true;
                }
            } while (!stop);

        }
        private static void convertTemp(int intNumToConvert, ref int celsius, ref int fahrenheit)
        {
            try
            {
                celsius = (intNumToConvert - 32) * 5 / 9;
                fahrenheit = (intNumToConvert * 9 / 5) + 32;
            }
            catch (ArithmeticException e)
            {
                Console.WriteLine("There was a problem converting the temperature.");
                Console.WriteLine(e.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine("An error occurred, please try again.");
                Console.WriteLine(e.Message);
            }
            return;
        }
        public static void convertTemp(double dblNumToConvert, ref double celsius, ref double fahrenheit)
        {
            try
            {
                celsius = (dblNumToConvert - 32) * 5 / 9;
                fahrenheit = (dblNumToConvert * 9 / 5) + 32;
            }
            catch (ArithmeticException e)
            {
                Console.WriteLine("There was a problem converting the temperature.");
                Console.WriteLine(e.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine("An unknown error occurred when converting the temperature.");
                Console.WriteLine(e.Message);
            }
        }
    }
}