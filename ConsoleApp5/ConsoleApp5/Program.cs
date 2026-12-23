//Square mySquare = new Square();
//mySquare.DrawSquare("*", 4);

//Palindrome myPalindrome = new Palindrome();

//if (myPalindrome.Check(1441))
//{
//    Console.WriteLine("true");
//}
//else
//{
//    Console.WriteLine("False");
//}

//Filter myFilter = new Filter();
//int[] nums = { 1, 2, 3, 4, 5 };
//int[] filter = { 1, 3, 5 };
//myFilter.FilterWork(nums, filter);


using System.ComponentModel;

class Square
{
    public void DrawSquare (string symbol, int length)
    {
        for (int i = 0; i < length; i++)
        {
            for (int j = 0; j < length; j++)
            {
                Console.Write(symbol);
            }
            Console.WriteLine();
        }
    }
}

class Palindrome
{
    public bool Check(int number)
    {
        int lenght = number.ToString().Length;
        int[] nums = new int[lenght];
        for (int i =0;i<lenght;i++)
        {
            nums[i] = number % 10;
            number /= 10;
        }
        bool IsPalindrome = false;
        int backrow = 1;

        for (int i=0;i<lenght/2;i++)
        {
            if (nums[i] == nums[^backrow])
            {
                IsPalindrome = true;
                backrow++;
            }
            else
            {
                IsPalindrome = false;
                break;
            }
        }
        
        
        
        return IsPalindrome;
    }
}
 
class Filter
{
    public int[] FilterWork(int[] nums, int[] filter)
    {
        int[] nums1 = new int[nums.Length];
        string[] filtering = new string[nums.Length];
        string[] filter1 = new string[filter.Length];

        for (int i = 0; i < nums.Length; i++)
{
            filtering[i] = nums[i].ToString();
        }

        for (int i = 0; i < filter.Length; i++)
        {
            filter1[i] = filter[i].ToString();
        }

        for (int i = 0; i < filter.Length; i++)
        {
            for (int j = 0; j < filtering.Length; j++)
            {
                if (filter1[i] == filtering[j])
                {
                    filtering[j] = "";
                }
            }
        }

        int extra = 0;
        for (int i = 0; i < filtering.Length; i++)
        {
            if (filtering[i] != "")
            {
                nums1[i-extra] = int.Parse(filtering[i]);
            }
            else
            {
                extra++;
            }
        }

        int[] numsdone = new int[nums.Length - extra];
        for(int i=0;i<numsdone.Length;i++)
        {
            numsdone[i] = nums1[i];
        }

        return numsdone;
    }
}

class WebSite
{
    private string _name;
    private string _path;
    private string _description;
    private string _ip;

    public WebSite(string Name, string Path, string Description, string Ip)
    {
        _name = Name;
        _path = Path;
        _description = Description;
        _ip = Ip;
    }

    public string Name
    {
        get { return _name; }
        set { _name = value; }
    }

    public string Path
    {
        get { return _path; }
        set { _path = value; }
    }

    public string Description
    {
        get { return _description; }
        set { _description = value; }
    }

    public string Ip
    {
        get { return _ip; }
        set { _ip = value; }
    }

}

class Journal
{
    private string _name;
    private int _year;
    private string _description;

    private int _number;
    private string _email;

    public Journal (string name, int year, string description, int number, string email)
    {
        _name = name;
        _year = year;
        _description = description;
        _number = number;
        _email = email;
    }

    public string Name
    {
        get { return _name; }
        set { _name = value; }
    }

    public int Year
    {
        get { return _year; }
        set { _year = value; }
    }

    public string Descprition
    {
        get { return _description; }
        set { _description = value; }
    }

    public int number
    {
        get { return _number; }
        set { _number = value; }
    }

    public string email
    {
        get { return _email; }
        set { _email = value; }
    }
}

class Shop
{
    private string _name;
    private string _adress;
    private string _descrpition;
    private int _number;
    private string _email;

    public Shop (string name, string adress, string description, int number, string email)
    {
        _name = name;
        _adress = adress;
        _descrpition = description;
        _number = number;
        _email = email;
    }

    public string Name
    {
        get { return _name; }
        set { _name = value; }
    }

    public string Adress
    {
        get { return _adress; }
        set { _adress = value; }
    }

    public string description
    {
        get { return _descrpition; }
        set { _descrpition = value; }
    }

    public int number
    {
        get { return _number; }
        set { _number = value; }
    }

    public string email
    {
        get { return _email; }
        set { _email = value; }
    }
}

class Tank
{
    private int _v;
    private string _material;
    private bool _status;

    public Tank (int v)
    {
        _v = v;
    }

    public Tank (int v, string material)
    {
        _v = v;
        _material = material;
    }

    public Tank (int v, string material, bool status)
    {
        _v = v;
        _material = material;
        _status = status;
    }

    public int V
    {
       get { return _v; }
       set { _v = value; }
    }

    public string material
    {
        get { return _material; }
        set { _material = value; }
    }

    public bool status
    {
        get { if (status)
            { Console.WriteLine("Full"); }
            else
            {
                Console.WriteLine("Empty");
            };
            return true;
        }

        set { status = value; }
    }
}