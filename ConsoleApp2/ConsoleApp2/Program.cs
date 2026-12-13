//Console.WriteLine("It's easy to win forgiveness for being wrong;\n\tbeing right is what gets you into real trouble.\nBjarne Stroustrup");
//int num1 = int.Parse(Console.ReadLine());
//int num2 = int.Parse(Console.ReadLine());
//int num3 = int.Parse(Console.ReadLine());
//int num4 = int.Parse(Console.ReadLine());
//int num5 = int.Parse(Console.ReadLine());

//int sum = num1 + num2 + num3 + num4 + num5;

//int min = Math.Min(Math.Min(Math.Min(Math.Min(num1, num2), num3), num4), num5);//Я загуглил честно
//int max = Math.Max(Math.Max(Math.Max(Math.Max(num1, num2), num3), num4), num5);

//int dob = num1 * num2 * num3 * num4 * num5;
//Console.WriteLine("Sum: " + sum + ", Min: " + min + ", Max: " + max + ", Product: " + dob);

//Console.WriteLine("Enter 6-digit number");

//int number = int.Parse(Console.ReadLine());
//if (number >= 100000 && number <= 999999)
//{
//    int firstDigit = number / 100000;
//    int secondDigit = (number / 10000) % 10;
//    int thirdDigit = (number / 1000) % 10;
//    int fourthDigit = (number / 100) % 10;
//    int fifthDigit = (number / 10) % 10;
//    int sixthDigit = number % 10;
//    int[] digits = { firstDigit, secondDigit, thirdDigit, fourthDigit, fifthDigit, sixthDigit };
//    for (int i = 5; i >= 0; i--)
//    {
//        Console.Write(digits[i]);
//    }
//}

//int num1 = 0;
//int num2 = 1;
//int limit1 = int.Parse(Console.ReadLine());
//int limit2 = int.Parse(Console.ReadLine());
//if (limit1==0)
//{
//    Console.WriteLine(0);
//}

//for (int i = 0; i < limit2; i++)
//{
//    if (i % 2 != 0)
//    {
//        num1 = num1 + num2;
//        if (num1 >= limit1 && num1 <= limit2)
//        {
//            Console.WriteLine(num1);
//        }
//        else if (num1 > limit2)
//        {
//            break;
//        }
//    }
//    else
//    {
//        num2 = num1 + num2;
//        if (num2 >= limit1 && num2 <= limit2)
//        {
//            Console.WriteLine(num2);
//        }
//        else if (num2 > limit2)
//        {
//            break;
//        }
//    }

//}

//int a = int.Parse(Console.ReadLine());
//int b = int.Parse(Console.ReadLine());
//if (a > b)
//{
//    int temp = a;
//    a = b;
//    b = temp;
//}
//for (int i = a; i <= b; i++)
//{
//    for (int j = 1; j <= i; j++)
//    {
//        Console.Write(i + " ");
//    }
//    Console.WriteLine();
//}

//int length = int.Parse(Console.ReadLine());
//string symbol = Console.ReadLine();
//Console.WriteLine("1 is vertical,2 is horizontal(horizontal by defualt)");
//int orientation = int.Parse(Console.ReadLine());
//if (orientation == 1)
//{
//    for (int i = 0; i < length; i++)
//    {
//        Console.WriteLine(symbol);
//    }
//}
//else
//{
//    for (int i = 0; i < length; i++)
//    {
//        Console.Write(symbol);
//    }
//}

//int num = int.Parse(Console.ReadLine());
//for (int i = 1; i <= num; i++)
//{
//    if ( i <10)
//    {
//        Console.Write(i + " ");
//    }
//    else
//    {
//        int temp = i;
//        int reversed = 0;

//        while (temp > 0)
//        {
//            reversed = reversed * 10 + temp % 10;
//            temp /= 10;
//        }

//        if (i == reversed)
//        {
//            Console.Write(i + " ");
//        }
//    }
//}

int num = int.Parse(Console.ReadLine());

for (int i = 1; i <= num; i++)
{
    for (int j = 1; j <= i; j++)
    {
        Console.Write(j + " ");
    }
    Console.WriteLine();
}