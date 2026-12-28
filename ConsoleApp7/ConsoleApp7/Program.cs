//string sequance = Console.ReadLine();
//char[] nums = { '1', '2', '3', '4', '5', '6', '7', '8', '9', '0' };
//try
//{
//    foreach (char num1 in sequance)
//    {
//        if (!char.IsNumber(num1))
//        {
//            throw new FormatException();
//        }

//    }
//}
//catch (FormatException)
//{
//    Console.WriteLine("Letter in num sequance");
//    throw;
//}
//int num = checked(int.Parse(sequance));

//100% НЕ СКОМУНИЗЖЕНО С ПРЕВЕДУЩЕГО ПРОЕКТА
//string input = Console.ReadLine();
//int result = 0;
//int n = 0;
//for (int i = input.Length - 1; i >= 0; i--)
//{
//    if (input[i] != '0' && input[i] != '1')
//    {
//        throw new FormatException();
//    }

//    if (input[i] == '1')
//    {
//        int multy = checked((int)Math.Pow(2, n));
//        result = checked(result + multy);
//    }
//    n++;
//}
//Console.WriteLine(result);

//string sequance = Console.ReadLine();
//int result = 1;
//try
//{
//    foreach (char num in sequance)
//    {
//        if (char.IsDigit(num))
//        {
//            result *= int.Parse(num.ToString());
//        }
//        else if (num != '*')
//        {
//            throw new FormatException();
//        }
//    }
//}
//catch(FormatException)
//{
//    Console.WriteLine("Why there smth except * and nums");
//    throw;
//}
//Console.WriteLine(result);

using System;
using System.Collections;

class CreditCard
{
    private int _CVC;
    private string _name;
    private string _surname;
    private string _thirdname;
    private string _date;

    public CreditCard(int CVC, string name, string surname, string thirdname, string date)
    {
        string[] check = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "0" };
        try
        {
            if (CVC <= 0 || CVC > 999)
            {
                throw new ArgumentOutOfRangeException();
            }

            foreach (char letter in name)
            {
                for (int i = 0; i < check.Length; i++)
                {
                    if (letter.ToString() == check[i])
                    {
                        throw new FormatException();
                    }
                }
            }

            foreach (char letter in surname)
            {
                for (int i = 0; i < check.Length; i++)
                {
                    if (letter.ToString() == check[i])
                    {
                        throw new FormatException();
                    }
                }
            }

            foreach (char letter in thirdname)
            {
                for (int i = 0; i < check.Length; i++)
                {
                    if (letter.ToString() == check[i])
                    {
                        throw new FormatException();
                    }
                }
            }

            string[] checker = date.Split('.');
            if (checker.Length != 3)
            {
                throw new FormatException();
            }


            int day = int.Parse(checker[0]);
            int month = int.Parse(checker[1]);
            int year = int.Parse(checker[2]);

            if (day < 1 || day > 31 || month < 1 || month > 12 || year < 1926 || year > 2026)
            {
                throw new ArgumentOutOfRangeException();
            }

        }
        catch (FormatException)
        {
            Console.WriteLine("Why there number here");
            throw;
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine("Wrong number");
            throw;
        }

        _CVC = CVC;
        _name = name;
        _surname = surname;
        _thirdname = thirdname;
        _date = date;
    }
}

class Worker
{
    public (string, int) Sallary(int money, int month)
    {
        (string, int) Sallary = ("Fixed Sallary:", money * month);
        return Sallary;
    }

    public (string,double) Sallary(double money, double hours)
    {
        (string, double) Sallary = ("Fixed Sallary:", money * hours);
        return Sallary;
    }

    public (string, int) Sallary(double bonus, int money)
    {
        (string, int) Sallary = ("Sallary with bonus:", money + Convert.ToInt32(bonus));
        return Sallary;
    }
}