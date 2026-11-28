
using System;
//Task1
//class Program
//{
//    static void Main()
//    {
//        int[,] arr = new int[5, 5];
//        Random random = new Random();

//        int min = 100;
//        int max = -100;
//        int minIndex = 0;
//        int maxIndex = 0;

//        int index = 0;

//        for (int i = 0; i < 5; i++)
//        {
//            for (int j = 0; j < 5; j++)
//            {
//                arr[i, j] = random.Next(-100, 101);

//                Console.Write(arr[i, j] + "\t");

//                if (arr[i, j] < min)
//                {
//                    min = arr[i, j];
//                    minIndex = index;
//                }

//                if (arr[i, j] > max)
//                {
//                    max = arr[i, j];
//                    maxIndex = index;
//                }

//                index++;
//            }

//            Console.WriteLine();
//        }

//        int start = Math.Min(minIndex, maxIndex);
//        int end = Math.Max(minIndex, maxIndex);

//        int sum = 0;
//        index = 0;

//        for (int i = 0; i < 5; i++)
//        {
//            for (int j = 0; j < 5; j++)
//            {
//                if (index > start && index < end)
//                {
//                    sum += arr[i, j];
//                }

//                index++;
//            }
//        }

//        Console.WriteLine("Минимум: " + min);
//        Console.WriteLine("Максимум: " + max);
//        Console.WriteLine("Сумма между ними: " + sum);
//    }
//}

//Task2
//class Program
//{
//    static void Main()
//    {
//        Console.Write("Введите выражение: ");
//        string expression = Console.ReadLine();

//        int result = 0;
//        int number = 0;
//        char operation = '+';

//        for (int i = 0; i < expression.Length; i++)
//        {
//            char symbol = expression[i];

//            if (symbol >= '0' && symbol <= '9')
//            {
//                number = number * 10 + (symbol - '0');
//            }
//            else if (symbol == '+' || symbol == '-')
//            {
//                if (operation == '+')
//                    result += number;
//                else
//                    result -= number;

//                operation = symbol;
//                number = 0;
//            }
//        }

//        if (operation == '+')
//            result += number;
//        else
//            result -= number;

//        Console.WriteLine("Результат: " + result);
//    }
//}

//Task3
class Program
{
    static void Main()
    {
        string text = "To be, or not to be, that is the question, " +
        "Whether 'tis nobler in the mind to suffer " +
        "The slings and arrows of outrageous fortune, " +
        "Or to take arms against a sea of troubles, " +
        "And by opposing end them? To die: to sleep; " +
        "No more; and by a sleep to say we end " +
        "The heart-ache and the thousand natural shocks " +
        "That flesh is heir to, 'tis a consummation " +
        "Devoutly to be wish'd. To die, to sleep";

        string badWord = "die";

        int count = 0;

        string[] words = text.Split(' ');

        for (int i = 0; i < words.Length; i++)
        {
            string cleanWord = words[i].Trim(',', '.', ':', ';', '?', '!');

            if (cleanWord == badWord)
            {
                int position = words[i].IndexOf(badWord);

                words[i] = words[i].Remove(position, badWord.Length)
                    .Insert(position, "***");

                count++;
            }
        }

        string result = string.Join(" ", words);

        Console.WriteLine("Результат:");
        Console.WriteLine(result);

        Console.WriteLine("\nСтатистика:");
        Console.WriteLine(count + " замены слова " + badWord);
    }
}