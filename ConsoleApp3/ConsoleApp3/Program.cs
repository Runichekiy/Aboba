//int[] nums = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
//Console.Write("even numbers: ");
//for (int i = 0; i < nums.Length; i++)
//{
//    if (nums[i] % 2 == 0)
//    {
//        Console.Write(nums[i] + ", ");
//    }
//}
//Console.WriteLine();
//Console.Write("odd numbers: ");
//for (int i = 0; i < nums.Length; i++)
//{

//    if (nums[i] % 2 != 0)
//    {
//        Console.Write(nums[i] + ", ");
//    }
//}
//Console.WriteLine();
//Console.Write("Unique numbers: ");
//for (int i = 0; i < nums.Length; i++)
//{

//    for (int j = 0; j < nums.Length; j++)
//    {
//        if (nums[i] == nums[j] && i != j)
//        {
//            break;
//        }
//        if (j == nums.Length - 1)
//        {
//            Console.Write(nums[i] + ", ");
//        }
//    }
//}

//int[] nums  = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
//int num = int.Parse(Console.ReadLine());
//for (int i = 0; i < nums.Length; i++)
//{
//    if (nums[i] < num)
//    {
//        Console.WriteLine(nums[i]);
//    }
//}

//int[] nums = { 7,6,5,3,4,7,6,5,8,7,6,5};
//int[] numcheck = { 0, 0, 0 };
//int count = 0;
//for(int i = 0; i<3; i++)
//{
//    int num = int.Parse(Console.ReadLine());
//    numcheck[i] = num;
//}

//for (int i = 0; i < nums.Length; i++)
//{
//    if (nums[i] == numcheck[0] && nums[i+1] == numcheck[1] && nums[i+2] == numcheck[2])
//    {
//        count++;
//    }
//}
//Console.WriteLine(count);

//int[] m = {1,25,3,50,4,75,5,100 };
//int[] n = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
//int[] copy = new int[n.Length];
//int index = 0;

//for (int i = 0; i < m.Length; i++)
//{
//    for (int j = 0; j < n.Length; j++)
//    {
//        if (m[i] == n[j])
//        {
//            for (int k = 0; k < copy.Length; k++)
//            {
//                if (copy[k] == m[i])
//                {
//                    break;
//                }
//                if (k == copy.Length - 1)
//                {
//                    copy[index] = m[i];
//                    index++;
//                }
//            }
//        }
//    }
//}
//for (int i = 0; i < copy.Length; i++)
//{
//    if (copy[i] != 0)
//    {
//        Console.Write(copy[i] + ", ");
//    }
//}

//string input = Console.ReadLine();
//string[] words = input.Split(' ');
//Console.WriteLine(words.Length);

//string input = Console.ReadLine();
//char[] arr = input.ToCharArray();
//Array.Reverse(arr);
//for (int i = 0; i < arr.Length; i++)
//{
//    Console.Write(arr[i]);
//}

//string input = Console.ReadLine();
//string[] words = input.Split(' ');
//int count = 0;
//foreach (string word in words)
//{
//    foreach(char letter in word)
//    {
//        if (letter == 'a' || letter == 'e' || letter == 'i' || letter == 'o' || letter == 'u' || letter == 'A' || letter == 'E' || letter == 'I' || letter == 'O' || letter == 'U')
//        {
//            count++;
//        }
//    }
//}
//Console.WriteLine(count);

//string input = Console.ReadLine();
//string lookfor = Console.ReadLine();
//string[] words = input.Split(' ');
//int Count = 0;
//foreach (string word in words)
//{
    
//    if(word == lookfor)
//    {
//        Count++;

//    }
//}
//Console.WriteLine(Count);

//string word = Console.ReadLine();
//char[] letters = new char[word.ToCharArray().Length];
//for (int i = 0; i < word.Length; i++)
//{
//    letters[i] = word[i];
//}


//for (int i = 0; i < letters.Length - 1; i++)
//{
//    for (int j = i + 1; j < letters.Length; j++)
//    {
//        if (letters[i] > letters[j])
//        {
//            char temp = letters[i];
//            letters[i] = letters[j];
//            letters[j] = temp;
//        }
//    }
//}

//while (true)
//{
//    for (int i = 0; i < letters.Length; i++)
//    {
//        Console.Write(letters[i]);
//    }
//    Console.WriteLine();

//    int pivot = letters.Length - 2;
//    while (pivot >= 0 && letters[pivot] >= letters[pivot + 1])
//    {
//        pivot--;
//    }

//    if (pivot < 0)
//    {
//        break;
//    }

//    int swapIndex = letters.Length - 1;
//    while (letters[swapIndex] <= letters[pivot])
//    {
//        swapIndex--;
//    }

//    char tempSwap = letters[pivot];
//    letters[pivot] = letters[swapIndex];
//    letters[swapIndex] = tempSwap;

//    int left = pivot + 1;
//    int right = letters.Length - 1;
//    while (left < right)
//    {
//        char tempRev = letters[left];
//        letters[left] = letters[right];
//        letters[right] = tempRev;
//        left++;
//        right--;
//    }
//}

string word = Console.ReadLine();
char[] list = new char[word.Length];
for (int i = 0; i < word.Length; i++)
{
    list[i] = word[i];
}

for (int i = 0; i < list.Length; i++)
{
    if (list[i] == ' ')
    {
        continue;
    }

    bool alreadyPrinted = false;
    for (int k = 0; k < i; k++)
    {
        if (list[k] == list[i])
        {
            alreadyPrinted = true;
            break;
        }
    }

    if (alreadyPrinted)
        {
        continue;
        }

    int count = 0;
    for (int j = 0; j < list.Length; j++)
    {
        if (list[i] == list[j])
        {
            count++;
        }
    }

    Console.WriteLine(list[i] + " : " + count);
}