using System;

namespace Assignment3_CSharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Assignment 3 Solutions");
            Console.WriteLine("Enter question number from 1 to 28:");
            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1: Q1(); break;
                case 2: Q2(); break;
                case 3: Q3(); break;
                case 4: Q4(); break;
                case 5: Q5(); break;
                case 6: Q6(); break;
                case 7: Q7(); break;
                case 8: Q8(); break;
                case 9: Q9(); break;
                case 10: Q10(); break;
                case 11: Q11(); break;
                case 12: Q12(); break;
                case 13: Q13(); break;
                case 14: Q14(); break;
                case 15: Q15(); break;
                case 16: Q16(); break;
                case 17: Q17(); break;
                case 18: Q18(); break;
                case 19: Q19(); break;
                case 20: Q20(); break;
                case 21: Q21(); break;
                case 22: Q22(); break;
                case 23: Q23(); break;
                case 24: Q24(); break;
                case 25: Q25(); break;
                case 26: Q26(); break;
                case 27: Q27(); break;
                case 28: Q28(); break;
                default: Console.WriteLine("Invalid choice"); break;
            }
        }

        static void Q1()
        {
            Console.Write("Enter number: ");
            int n = int.Parse(Console.ReadLine());
            if (n % 3 == 0 && n % 4 == 0)
                Console.WriteLine("Yes");
            else   
                Console.WriteLine("No");
        }

        static void Q2()
        {
            Console.Write("Enter integer: ");
            int n = int.Parse(Console.ReadLine());
            if (n < 0)
                Console.WriteLine("Negative");
            else
                Console.WriteLine("Positive");
        }

        static void Q3()
        {
            Console.Write("Enter 3 integers: ");
            int a = int.Parse(Console.ReadLine());
            int b = int.Parse(Console.ReadLine());
            int c = int.Parse(Console.ReadLine());

            int max = a;
            int min = a;

            if (b > max) max = b;
            if (c > max) max = c;

            if (b < min) min = b;
            if (c < min) min = c;

            Console.WriteLine("Max element = " + max);
            Console.WriteLine("Min element = " + min);
        }

        static void Q4()
        {
            Console.Write("Enter integer: ");
            int n = int.Parse(Console.ReadLine());
            if (n % 2 == 0)
                Console.WriteLine("Even");
            else
                Console.WriteLine("Odd");
        }

        static void Q5()
        {
            Console.Write("Enter character: ");
            char ch = char.ToLower(Console.ReadKey().KeyChar);
            Console.WriteLine();

            if (ch == 'a' || ch == 'e' || ch == 'i' || ch == 'o' || ch == 'u')
                Console.WriteLine("Vowel");
            else
                Console.WriteLine("Consonant");
        }

        static void Q6()
        {
            Console.Write("Enter integer: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 1; i <= n; i++)
            {
                Console.Write(i);
                if (i < n) Console.Write(", ");
            }
        }

        static void Q7()
        {
            Console.Write("Enter integer: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 1; i <= 12; i++)
            {
                Console.Write(n * i);
                if (i < 12) Console.Write(" ");
            }
        }

        static void Q8()
        {
            Console.Write("Enter integer: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 2; i <= n; i += 2)
            {
                Console.Write(i);
                if (i + 2 <= n) Console.Write(" ");
            }
        }

        static void Q9()
        {
            Console.Write("Enter base: ");
            int num = int.Parse(Console.ReadLine());
            Console.Write("Enter power: ");
            int power = int.Parse(Console.ReadLine());

            int result = 1;
            for (int i = 1; i <= power; i++)
            {
                result *= num;
            }

            Console.WriteLine(result);
        }

        static void Q10()
        {
            Console.WriteLine("Enter marks of five subjects:");
            int total = 0;

            for (int i = 1; i <= 5; i++)
            {
                Console.Write("Subject " + i + ": ");
                total += int.Parse(Console.ReadLine());
            }

            double average = total / 5.0;
            double percentage = average;

            Console.WriteLine("Total marks = " + total);
            Console.WriteLine("Average Marks = " + average);
            Console.WriteLine("Percentage = " + percentage);
        }

        static void Q11()
        {
            Console.Write("Enter month number: ");
            int month = int.Parse(Console.ReadLine());

            if (month == 1 || month == 3 || month == 5 || month == 7 || month == 8 || month == 10 || month == 12)
                Console.WriteLine("Days in Month: 31");
            else if (month == 4 || month == 6 || month == 9 || month == 11)
                Console.WriteLine("Days in Month: 30");
            else if (month == 2)
                Console.WriteLine("Days in Month: 28");
            else
                Console.WriteLine("Invalid month");
        }

        static void Q12()
        {
            Console.Write("Enter first number: ");
            double a = double.Parse(Console.ReadLine());

            Console.Write("Enter operator (+,-,*,/): ");
            char op = char.Parse(Console.ReadLine());

            Console.Write("Enter second number: ");
            double b = double.Parse(Console.ReadLine());

            switch (op)
            {
                case '+':
                    Console.WriteLine("Result = " + (a + b));
                    break;
                case '-':
                    Console.WriteLine("Result = " + (a - b));
                    break;
                case '*':
                    Console.WriteLine("Result = " + (a * b));
                    break;
                case '/':
                    if (b != 0)
                        Console.WriteLine("Result = " + (a / b));
                    else
                        Console.WriteLine("Cannot divide by zero");
                    break;
                default:
                    Console.WriteLine("Invalid operator");
                    break;
            }
        }

        static void Q13()
        {
            Console.Write("Enter string: ");
            string text = Console.ReadLine();
            string reversed = "";

            for (int i = text.Length - 1; i >= 0; i--)
            {
                reversed += text[i];
            }

            Console.WriteLine("Reversed string = " + reversed);
        }

        static void Q14()
        {
            Console.Write("Enter integer: ");
            int n = int.Parse(Console.ReadLine());
            int reversed = 0;

            while (n != 0)
            {
                int digit = n % 10;
                reversed = reversed * 10 + digit;
                n /= 10;
            }

            Console.WriteLine("Reversed number = " + reversed);
        }

        static void Q15()
        {
            Console.Write("Input starting number of range: ");
            int start = int.Parse(Console.ReadLine());

            Console.Write("Input ending number of range: ");
            int end = int.Parse(Console.ReadLine());

            Console.WriteLine("The prime numbers are:");

            for (int n = start; n <= end; n++)
            {
                if (n < 2) continue;

                bool isPrime = true;
                for (int i = 2; i < n; i++)
                {
                    if (n % i == 0)
                    {
                        isPrime = false;
                        break;
                    }
                }

                if (isPrime)
                    Console.Write(n + " ");
            }
        }

        static void Q16()
        {
            Console.Write("Enter decimal number: ");
            int n = int.Parse(Console.ReadLine());

            if (n == 0)
            {
                Console.WriteLine("Binary = 0");
                return;
            }

            string binary = "";

            while (n > 0)
            {
                binary = (n % 2) + binary;
                n /= 2;
            }

            Console.WriteLine("Binary = " + binary);
        }

        static void Q17()
        {
            Console.Write("Enter x1: ");
            double x1 = double.Parse(Console.ReadLine());
            Console.Write("Enter y1: ");
            double y1 = double.Parse(Console.ReadLine());

            Console.Write("Enter x2: ");
            double x2 = double.Parse(Console.ReadLine());
            Console.Write("Enter y2: ");
            double y2 = double.Parse(Console.ReadLine());

            Console.Write("Enter x3: ");
            double x3 = double.Parse(Console.ReadLine());
            Console.Write("Enter y3: ");
            double y3 = double.Parse(Console.ReadLine());

            double area = x1 * (y2 - y3) + x2 * (y3 - y1) + x3 * (y1 - y2);

            if (area == 0)
                Console.WriteLine("Points lie on one straight line");
            else
                Console.WriteLine("Points do not lie on one straight line");
        }

        static void Q18()
        {
            Console.Write("Enter time taken in hours: ");
            double hours = double.Parse(Console.ReadLine());

            if (hours >= 2 && hours < 3)
                Console.WriteLine("Highly efficient");
            else if (hours >= 3 && hours < 4)
                Console.WriteLine("Increase your speed");
            else if (hours >= 4 && hours <= 5)
                Console.WriteLine("You need training to improve speed");
            else if (hours > 5)
                Console.WriteLine("You are required to leave the company");
            else
                Console.WriteLine("Invalid input");
        }

        static void Q19()
        {
            Console.Write("Enter n: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (i == j)
                        Console.Write("1 ");
                    else
                        Console.Write("0 ");
                }
                Console.WriteLine();
            }
        }

        static void Q20()
        {
            Console.Write("Enter array size: ");
            int n = int.Parse(Console.ReadLine());
            int[] arr = new int[n];
            int sum = 0;

            for (int i = 0; i < n; i++)
            {
                Console.Write("Element " + i + ": ");
                arr[i] = int.Parse(Console.ReadLine());
                sum += arr[i];
            }

            Console.WriteLine("Sum = " + sum);
        }

        static void Q21()
        {
            Console.Write("Enter size of arrays: ");
            int n = int.Parse(Console.ReadLine());

            int[] arr1 = new int[n];
            int[] arr2 = new int[n];
            int[] merged = new int[n * 2];

            Console.WriteLine("Enter first sorted array:");
            for (int i = 0; i < n; i++)
                arr1[i] = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter second sorted array:");
            for (int i = 0; i < n; i++)
                arr2[i] = int.Parse(Console.ReadLine());

            int k = 0;
            for (int i = 0; i < n; i++)
                merged[k++] = arr1[i];

            for (int i = 0; i < n; i++)
                merged[k++] = arr2[i];

            for (int i = 0; i < merged.Length - 1; i++)
            {
                for (int j = i + 1; j < merged.Length; j++)
                {
                    if (merged[i] > merged[j])
                    {
                        int temp = merged[i];
                        merged[i] = merged[j];
                        merged[j] = temp;
                    }
                }
            }

            Console.WriteLine("Merged sorted array:");
            for (int i = 0; i < merged.Length; i++)
                Console.Write(merged[i] + " ");
        }

        static void Q22()
        {
            Console.Write("Enter array size: ");
            int n = int.Parse(Console.ReadLine());
            int[] arr = new int[n];
            bool[] visited = new bool[n];

            for (int i = 0; i < n; i++)
            {
                Console.Write("Element " + i + ": ");
                arr[i] = int.Parse(Console.ReadLine());
            }

            for (int i = 0; i < n; i++)
            {
                if (visited[i]) continue;

                int count = 1;
                for (int j = i + 1; j < n; j++)
                {
                    if (arr[i] == arr[j])
                    {
                        count++;
                        visited[j] = true;
                    }
                }

                Console.WriteLine(arr[i] + " occurs " + count + " times");
            }
        }

        static void Q23()
        {
            Console.Write("Enter array size: ");
            int n = int.Parse(Console.ReadLine());
            int[] arr = new int[n];

            for (int i = 0; i < n; i++)
            {
                Console.Write("Element " + i + ": ");
                arr[i] = int.Parse(Console.ReadLine());
            }

            int max = arr[0];
            int min = arr[0];

            for (int i = 1; i < n; i++)
            {
                if (arr[i] > max) max = arr[i];
                if (arr[i] < min) min = arr[i];
            }

            Console.WriteLine("Maximum = " + max);
            Console.WriteLine("Minimum = " + min);
        }

        static void Q24()
        {
            Console.Write("Enter array size: ");
            int n = int.Parse(Console.ReadLine());
            int[] arr = new int[n];

            for (int i = 0; i < n; i++)
            {
                Console.Write("Element " + i + ": ");
                arr[i] = int.Parse(Console.ReadLine());
            }

            for (int i = 0; i < n - 1; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    if (arr[i] < arr[j])
                    {
                        int temp = arr[i];
                        arr[i] = arr[j];
                        arr[j] = temp;
                    }
                }
            }

            Console.WriteLine("Second largest = " + arr[1]);
        }

        static void Q25()
        {
            Console.Write("Enter array size: ");
            int n = int.Parse(Console.ReadLine());
            int[] arr = new int[n];

            for (int i = 0; i < n; i++)
            {
                Console.Write("Element " + i + ": ");
                arr[i] = int.Parse(Console.ReadLine());
            }

            int maxDistance = 0;

            for (int i = 0; i < n; i++)
            {
                for (int j = n - 1; j > i; j--)
                {
                    if (arr[i] == arr[j])
                    {
                        int distance = j - i - 1;
                        if (distance > maxDistance)
                            maxDistance = distance;
                        break;
                    }
                }
            }

            Console.WriteLine("Longest distance = " + maxDistance);
        }

        static void Q26()
        {
            Console.Write("Enter words: ");
            string input = Console.ReadLine();

            string[] words = input.Split(' ');

            for (int i = words.Length - 1; i >= 0; i--)
            {
                Console.Write(words[i]);
                if (i > 0) Console.Write(" ");
            }
        }

        static void Q27()
        {
            Console.Write("Enter rows: ");
            int rows = int.Parse(Console.ReadLine());

            Console.Write("Enter columns: ");
            int cols = int.Parse(Console.ReadLine());

            int[,] arr1 = new int[rows, cols];
            int[,] arr2 = new int[rows, cols];

            Console.WriteLine("Enter elements of first array:");
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write("Element [" + i + "," + j + "]: ");
                    arr1[i, j] = int.Parse(Console.ReadLine());
                }
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    arr2[i, j] = arr1[i, j];
                }
            }

            Console.WriteLine("Second array:");
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write(arr2[i, j] + " ");
                }
                Console.WriteLine();
            }
        }

        static void Q28()
        {
            Console.Write("Enter array size: ");
            int n = int.Parse(Console.ReadLine());
            int[] arr = new int[n];

            for (int i = 0; i < n; i++)
            {
                Console.Write("Element " + i + ": ");
                arr[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("Array in reverse order:");
            for (int i = n - 1; i >= 0; i--)
            {
                Console.Write(arr[i] + " ");
            }
        }
    }
}