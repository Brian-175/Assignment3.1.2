using System.ComponentModel.Design;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter a year:");
        int year = Convert.ToInt32(Console.ReadLine());
        if (LeapYearCheck.LeapYear(year))
        {
            Console.WriteLine($"{year} is a leap year.");

        }
        else
        {
            Console.WriteLine($"{year} is not a leap year.");
        }
    }
}

public class LeapYearCheck
{
    public static bool LeapYear(int year)
    {
        if (year % 4 == 0)
        {
            if (year % 100 == 0)
            {
                if (year % 400 == 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return true;
            }
        }
        else
        {
            return false;
        }

    }

}