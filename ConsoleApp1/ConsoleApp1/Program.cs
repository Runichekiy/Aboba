
//Console.WriteLine("Enter number 1-100: ");
//int number = int.Parse(Console.ReadLine());
//if (number >= 1 && number <= 100)
//{
//    if (number % 3 == 0)
//{
//    Console.WriteLine("Fizz");
//}
//else if (number % 5 == 0)
//{
//    Console.WriteLine("Buzz");
//}
//else if (number % 3 == 0 && number % 5 == 0)
//{
//    Console.WriteLine("FizzBuzz");
//}

//else
//{
//    Console.WriteLine(number);
//}
//}
//else
//{
//    Console.WriteLine("Invalid number. Please enter a number between 1 and 100.");
//}


//Console.WriteLine("Enter number");
//int number1 = int.Parse(Console.ReadLine());
//Console.WriteLine("Enter percent");
//int number2 = int.Parse(Console.ReadLine());
//Console.WriteLine(number2 + "% from " + number1 + " is " + (number1 * number2 / 100));

//Console.WriteLine("Enter number");
//int number1 = int.Parse(Console.ReadLine());
//Console.WriteLine("Enter number");
//int number2 = int.Parse(Console.ReadLine());
//Console.WriteLine("Enter number");
//int number3 = int.Parse(Console.ReadLine());
//Console.WriteLine("Enter number");
//int number4 = int.Parse(Console.ReadLine());
//Console.Write(number1);
//Console.Write(number2);
//Console.Write(number3);
//Console.Write(number4);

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
//    int firstNum = int.Parse(Console.ReadLine());
//    int secondNum = int.Parse(Console.ReadLine());
//    if (firstNum >= 1 && firstNum <= 6 && secondNum >= 1 && secondNum <= 6)
//    {
//        int[] digits = { firstDigit, secondDigit, thirdDigit, fourthDigit, fifthDigit, sixthDigit };
//        int temp = digits[firstNum - 1];
//        digits[firstNum - 1] = digits[secondNum - 1];
//        digits[secondNum - 1] = temp;
//        for (int i = 0; i < digits.Length; i++)
//        {
//            Console.Write(digits[i]);
//        }
//    }
//    else
//    {
//        Console.WriteLine("Invalid positions. Please enter numbers between 1 and 6.");
//    }

//}
//else
//{
//    Console.WriteLine("Invalid number. Please enter a 6-digit number.");
//}

//int d = int.Parse(Console.ReadLine());
//int m = int.Parse(Console.ReadLine());
//int year = int.Parse(Console.ReadLine());


//int K = year % 100;
//int J = year / 100;

//int h = (d + (13 * (m + 1)) / 5 + K + K / 4 + J / 4 + 5 * J) % 7;

//if (m >= 1 && m <= 2)
//{
//    Console.Write("Winter");
//}
//else if (m >= 3 && m <= 5)
//{
//    Console.Write("Spring");
//}
//else if (m >= 6 && m <= 8)
//{
//    Console.Write("Summer");
//}
//else if (m >= 9 && m <= 11)
//{
//    Console.Write("Autumn");
//}
//else if (m == 12)
//{
//    Console.Write("Winter");
//}

//string[] dnames = { "Saturday", "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday" };
//Console.WriteLine(" " + dnames[h]);

//int number = int.Parse(Console.ReadLine());
//int numberCopy = number;
//int len = number.ToString().Length;
//int count = 0;
//for (int i = 0; i < len; i++)
//{
//    int digit = number % 10;
//    count += digit* digit * digit;
//    number /= 10;
//}
//if (count == numberCopy)
//{
//    Console.WriteLine("Armstrong number");
//}
//else
//{
//    Console.WriteLine("Not Armstrong number");
//}

//int number = int.Parse(Console.ReadLine());
//int sum = 1;
//for (int i = 2; i < number; i++)
//{
//    if (number % i == 0)
//    {
//        sum += i;
//    }
//}
//if (sum == number)
//{
//    Console.WriteLine("Perfect number");
//}
//else
//{
//    Console.WriteLine("Not perfect number");
//}