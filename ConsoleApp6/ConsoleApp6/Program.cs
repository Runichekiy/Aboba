//Calculator();
//Translator();
Console.WriteLine(EquationChecker());

void Calculator()
{
    int choice = 0;
    try
    {
        Console.WriteLine("Menu\n1-Bi to Dec\n2-Dec to Bi");
        choice = int.Parse(Console.ReadLine() ?? "");
        if (2 < choice || choice < 1)
        {
            throw new ArgumentOutOfRangeException();
        }

        Console.WriteLine("Enter number");
        string input = Console.ReadLine() ?? "";

        if (choice == 1)
        {
            if (input == "")
            {
                throw new FormatException();
            }

            int result = 0;
            int n = 0;
            for (int i = input.Length - 1; i >= 0; i--)
            {
                if (input[i] != '0' && input[i] != '1')
                {
                    throw new FormatException();
                }

                if (input[i] == '1')
                {
                    int multy = checked((int)Math.Pow(2, n));
                    result = checked(result + multy);
                }
                n++;
            }
            Console.WriteLine(result);
        }
        else
        {
            int a = int.Parse(input);
            if (a < 0)
            {
                throw new ArgumentOutOfRangeException();
            }

            int temp = a;
            int count = 0;
            do
            {
                temp /= 2;
                count++;
            } while (temp > 0);

            int[] massive = new int[count];
            for (int i = 0; i < count; i++)
            {
                massive[i] = a % 2;
                a /= 2;
            }

            for (int i = count - 1; i >= 0; i--)
            {
                Console.Write(massive[i]);
            }
            Console.WriteLine();
        }
    }
    catch (ArgumentOutOfRangeException)
    {
        Console.WriteLine("Wrong argument");
    }
    catch (FormatException)
    {
        Console.WriteLine("Wrong input");
    }
    catch (OverflowException)
    {
        Console.WriteLine("Out of int range");
    }
} // checked тоже подсмотрел в интернете

void Translator()
{
    string input = Console.ReadLine();
    switch(input.ToLower())
    {
        case "one":
            Console.WriteLine("1");
            break;
        case "two":
            Console.WriteLine("2");
            break;
        case "three":
            Console.WriteLine("3");
            break;
        case "four":
            Console.WriteLine("4");
            break;
        case "five":
            Console.WriteLine("5");
            break;
        case "six":
            Console.WriteLine("6");
            break;
        case "seven":
            Console.WriteLine("7");
            break;
        case "eight":
            Console.WriteLine("8");
            break;
        case "nine":
            Console.WriteLine("9");
            break;
        default:
            Console.WriteLine("Unknown input");
            break;
    }
    

}

bool EquationChecker()
{
    string[] symbols = { "<=", ">=", "==", "!=", "<", ">" };
    string equationSymbol = "";
    string a = "";
    string b = "";
    int alpha;
    int beta;
    string sequance = Console.ReadLine();
    char[] sequance1 = new char[sequance.Length];
    int index = 0;
    
    foreach(char letter in sequance)
    {
        sequance1[index] = letter;
        index++;
    }
    bool Half = false;
    for (int i=0;i<sequance1.Length;i++)
    {
        if (!char.IsNumber(sequance1[i]))
        {
            if (!char.IsNumber(sequance1[i + 1]))
            {
                string temp = sequance[i].ToString() + sequance1.ToString();
                for(int j = 0;j<4;j++)
                {
                    
                    if(temp == symbols[j])
                    {
                        equationSymbol = temp;
                    }
                   
                }
                Half = true;
            }
            else
            {
                string temp = sequance1[i].ToString();
                for(int j=4;j<6;j++)
                {
                    if(temp == symbols[j])
                    {
                        equationSymbol = temp;
                    }
                }
                Half = true;
            }    
        }
        else
        {
            if(Half)
            {
                b += sequance1[i].ToString();
            }
            else 
            {
                a += sequance1[i].ToString();
            }
        }
    }

    alpha = int.Parse(a);
    beta = int.Parse(b);
    
    switch(equationSymbol)
    {
        case "<=":
            return alpha <= beta;
        case ">=":
            return alpha >= beta;
        case "==":
            return alpha == beta;
        case "!=":
            return alpha != beta;
        case "<":
            return alpha < beta;
        case ">":
            return alpha > beta;
    }
    return false;



}

class BorderPasport
{
    private int _number;
    private string _name;
    private string _surname;
    private string _thirdname;
    private string _date;

    public BorderPasport(int number, string name, string surname, string thirdname, string date)
    {
        string[] check = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "0" };
        try
        {
            if (number <= 0)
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

        _number = number;
        _name = name;
        _surname = surname;
        _thirdname = thirdname;
        _date = date;
    }
}

class BankAccount
{
    private int _balance = 0;
    
    public BankAccount(int balance)
    {
        try
        {
           if (balance<0)
            {
                throw new FormatException();
            }
        }
        catch(FormatException)
        {
            Console.WriteLine("Negative balance");
            throw;
        }
        _balance = balance;
    }
    public int balance
    {
        get { return _balance; }
    }

    public int WithdrawMoney (int count)
    {
        try
        {
            if (count > _balance)
            {
                throw new ArgumentOutOfRangeException();
            }
            if (count<0)
            {
                throw new FormatException();
            }
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine("Insufficient money");
            throw;
        }
        catch (FormatException)
        {
            Console.WriteLine("Why its negative ?");
            throw;
        }

        _balance -= count;
        return count;
    }

    public void AddMoney(int count)
    {
        try
        {
            if (count < 0)
            {
                throw new FormatException();
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("Why its negative?");
            throw;
        }
        _balance += checked(_balance + count);
    }
}