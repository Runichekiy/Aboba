Random random = new Random();

//double max = 0;
//double min = 0;
//double sum = 0;
//double sumpair = 0;
//double sumodd = 0;

int[] a = new int[5];
double[,] b = new double[3, 4];
for (int i = 0; i < a.Length; i++)
{
    a[i] = int.Parse(Console.ReadLine());
}
for (int i = 0; i < b.GetLength(0); i++)
{
    for (int j = 0; j < b.GetLength(1); j++)
    {
        b[i, j] = (random.NextDouble() * 99.9 + 1.0);
    }
}

for (int i = 0; i < a.Length; i++)
{
    Console.Write(a[i] + " ");
}
Console.WriteLine();

for (int i = 0; i < b.GetLength(0); i++)
{
    for (int j = 0; j < b.GetLength(1); j++)
    {
        Console.Write(b[i, j] + " ");
    }
    Console.WriteLine();
}

//for (int i = 0; i < a.Length; i++)
//{
//    if (i==0)
//    {
//        max = a[i];
//        min = a[i];
//    }
//    else
//    {
//        if (a[i] > max)
//        {
//            max = a[i];
//        }
//        else if (a[i] < min)
//        {
//            min = a[i];
//        }
//    }
//}
//Console.WriteLine("\n\n\n");
//Console.WriteLine($"Max: {max}, Min: {min}");

//for (int i = 0; i < b.GetLength(0); i++)
//{
//    for (int j = 0; j < b.GetLength(1); j++)
//    {
//        if (i == 0 && j == 0)
//        {
//            max = b[i, j];
//            min = b[i, j];
//        }
//        else
//        {
//            if (b[i, j] > max)
//            {
//                max = b[i, j];
//            }
//            else if (b[i, j] < min)
//            {
//                min = b[i, j];
//            }
//        }
//    }
//}
//Console.WriteLine($"Max: {max}, Min: {min}");

//for (int i = 0; i < a.Length; i++)
//{
//    sum += a[i];
//}
//Console.WriteLine($"Sum: {sum} \n");


//for (int i = 0; i < b.GetLength(0); i++)
//{
//    for (int j = 0; j < b.GetLength(1); j++)
//    {
//        sum += b[i, j];
//    }
//}
//Console.WriteLine($"Sum: {sum} \n");

//for (int i = 0; i < a.Length; i++)
//{
//    if (a[i] % 2 == 0)
//    {
//        sumpair += a[i];
//    }
//}
//Console.WriteLine($"Sum of even numbers: {sumpair} \n");

//for (int i = 0; i < b.GetLength(0); i++)
//{
//    for (int j = 0; j < b.GetLength(1); j++)
//    {
//        if (j % 2 != 0)
//        {
//            sumpair += b[i, j];
//        }
//    }
//}
//Console.WriteLine($"Sum of even numbers in matrix: {sumpair} \n");

//int[,] a = new int[5, 5];
//int max = 0;
//int min = 0;
//int sum = 0;
//for (int i = 0; i < a.GetLength(0); i++)
//{
//    for (int j = 0; j < a.GetLength(1); j++)
//    {
//        a[i, j] = random.Next(-100, 100);
//    }
//}

//for (int i = 0; i < a.GetLength(0); i++)
//{
//    for (int j = 0; j < a.GetLength(1); j++)
//    {
//        if (i == 0 && j == 0)
//        {
//            max = a[i, j];
//            min = a[i, j];
//        }
//        else
//        {
//            if (a[i, j] > max)
//            {
//                max = a[i, j];
//            }
//            else if (a[i, j] < min)
//            {
//                min = a[i, j];
//            }
//        }
//    }
//}
//bool Inrange = false;

//for (int i = 0; i < a.GetLength(0); i++)
//{
//    for (int j = 0; j < a.GetLength(1); j++)
//    {
//        if (Inrange)
//        {
//            sum += a[i, j];
//        }
//        else if (a[i, j] == min && !Inrange || a[i, j] == max && !Inrange)
//        {
//            Inrange = true;
//        }
//        else if (a[i, j] == max && Inrange || a[i, j] == min && Inrange)
//        {
//            Inrange = false;
//        }
//    }
//}

//Console.WriteLine(sum);

//string[] Plain = {"a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m", "n", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x", "y", "z" };
//string[] Cipher = {"x", "y", "z", "a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m", "n", "o", "p", "q", "r", "s", "t", "u", "v", "w" };
//string sentence = Console.ReadLine();
//foreach (char letter in sentence)
//{
//    if (letter == ' ')
//    {
//        Console.Write(' ');
//        continue;
//    }

//    bool matched = false;

//    for (int i = 0; i < Plain.Length; i++)
//    {
//        if (letter.ToString() == Plain[i])
//        {
//            Console.Write(Cipher[i]);
//            matched = true;
//            break;
//        }
//    }

//    if (!matched)
//    {
//        Console.Write(letter);
//    }
//}

//int[,] a = new int[5, 5];
//int[,] b = new int[5, 5];
//for (int i = 0; i < a.GetLength(0); i++)
//{
//    for (int j = 0; j < a.GetLength(1); j++)
//    {
//        a[i, j] = random.Next(-100, 100);
//    }
//}

//for (int i = 0; i < b.GetLength(0); i++)
//{
//    for (int j = 0; j < b.GetLength(1); j++)
//    {
//        b[i, j] = random.Next(-100, 100);
//    }
//}

//int x = int.Parse(Console.ReadLine());

//for (int i = 0; i < a.GetLength(0); i++)
//{
//    for (int j = 0; j < a.GetLength(1); j++)
//    {
//        a[i, j] *= x;
//    }
//}

//for (int i = 0; i < a.GetLength(0); i++)
//{
//    for (int j = 0; j < a.GetLength(1); j++)
//    {
//        a[i,j] += b[i,j];
//    }
//}

//for (int i = 0; i < a.GetLength(0); i++)
//{
//    for (int j = 0; j < a.GetLength(1); j++)
//    {
//        a[i, j] *= b[i, j];
//    }
//}

//string sentence = Console.ReadLine();
//int a = 0;
//foreach (char letter in sentence)
//{
//    if (letter == '+')
//    {
//        a = 1;
//        break;
//    }
//    else if (letter == '-')
//    {
//        a = 0;
//        break;
//    }
//}
//string[] parts = new string[3];

//if (a == 1)
//{
//    parts = sentence.Split('+');
//    int num1 = int.Parse(parts[0]);
//    int num2 = int.Parse(parts[1]);

//    Console.WriteLine($"Result: {num1 + num2}");
//}

//else if (a == 0)
//{
//    parts = sentence.Split('-');
//    int num1 = int.Parse(parts[0]);
//    int num2 = int.Parse(parts[1]);

//    Console.WriteLine($"Result: {num1 - num2}");
//}

//string sentence = Console.ReadLine();
//string[] split = sentence.Split(' ');
//split[0] = char.ToUpper(split[0][0]) + split[0].Substring(1);

//for (int i = 0; i < split.Length; i++)
//{
//    bool NextHigh = false;
//    foreach (char letter in split[i])
//    {
//        if (letter == '.' || letter == '!' || letter == '?')
//        {
//            NextHigh = true;
//        }
//    }
//    if (NextHigh)
//    {
//        split[i + 1] = char.ToUpper(split[i + 1][0]) + split[i + 1].Substring(1);
//    }
//}

//for (int i = 0; i < split.Length; i++)
//{
//    Console.Write(split[i] + " ");
//}

//string sentence = Console.ReadLine();
//string ban = Console.ReadLine();
//string[] split = sentence.Split(' ');



//for (int i = 0; i < split.Length; i++)
//{
//    string clear = split[i].TrimEnd(',', ':', '!', '?', '.');
//    if (clear == ban)
//    {
//        string temp = "";
//        foreach (char letter in split[i])
//        {
//            if (letter == ',' || letter == '?' || letter == '!' || letter == ':' || letter == '.')
//            {
//                temp = letter.ToString();
//            }
//            else
//            {
//                continue;
//            }
//        }
//        int lenght = split[i].Length;
//        split[i] = "*";
//        if (temp == "")
//        {
//            for (int j = 0; j < lenght - 1; j++)
//            {
//                split[i] += "*";
//            }
//        }
//        else
//        {
//            for(int j = 0; j < lenght - 2;j++)
//            {
//                split[i] += "*";
//            }
//            split[i] += temp;
//        }
//    }
//}

//for (int i = 0; i < split.Length; i++)
//{
//    Console.Write(split[i] + " ");
//}

//string[] alphabet = { "a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m", "n", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x", "y", "z" };
//string sentence = Console.ReadLine();
//int cipherstep = int.Parse(Console.ReadLine());
//string[] cipher = { "a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m", "n", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x", "y", "z" };
//for (int i=0;i<cipher.Length;i++)
//{
//    if (i+cipherstep > cipher.Length)
//    {
//        cipher[i] = alphabet[i + cipherstep - cipher.Length];
//    }
//    else if (i + cipherstep < 0)
//    {
//        cipher[i] = alphabet[i + cipherstep + cipher.Length];
//    }
//    else
//    {
//        cipher[i] = alphabet[i + cipherstep];
//    }
//}
//foreach (char letter in sentence)
//{
//    if (letter == ' ')
//    {
//        Console.Write(' ');
//        continue;
//    }

//    bool matched = false;

//    for (int i = 0; i < alphabet.Length; i++)
//    {
//        if (letter.ToString() == alphabet[i])
//        {
//            Console.Write(cipher[i]);
//            matched = true;
//            break;
//        }
//    }

//    if (!matched)
//    {
//        Console.Write(letter);
//    }
//}



//string numbers = Console.ReadLine();
//string[] split = numbers.Split(" ");
//int[,] a = new int[int.Parse(split[0]), int.Parse(split[1])];

//for (int i = 0; i < a.GetLength(0); i++)
//{
//    for (int j = 0; j < a.GetLength(1); j++)
//    {
//        a[i, j] = random.Next(-100, 100);
//    }
//}
//for (int i = 0;i<a.GetLength(0);i++)
//{
//    for (int j = 0;j<a.GetLength(1);j++)
//    {
//        a[i, j] *= int.Parse(split[2]);
//    }
//}

//for (int j = 0;j < a.GetLength(1);j++)
//{
//    for (int i = 0;i<a.GetLength(0);i++)
//    {
//        Console.Write(a[i, j] + " ");
//    }
//    Console.WriteLine();
//}