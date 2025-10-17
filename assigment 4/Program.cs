using System;
using System.Linq;

namespace Assignments
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1
            int n1 = int.Parse(Console.ReadLine());
            for (int i = 1; i <= n1; i++)
            {
                Console.Write(i);
                if (i < n1) Console.Write(", ");
            }
            Console.WriteLine();

            // 2
            int n2 = int.Parse(Console.ReadLine());
            for (int i = 1; i <= 12; i++)
            {
                Console.Write(n2 * i + " ");
            }
            Console.WriteLine();

            // 3
            int n3 = int.Parse(Console.ReadLine());
            for (int i = 2; i <= n3; i += 2)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();

            // 4
            string[] powInput = Console.ReadLine().Split();
            int baseNum = int.Parse(powInput[0]);
            int exp = int.Parse(powInput[1]);
            int result = 1;
            for (int i = 0; i < exp; i++)
            {
                result *= baseNum;
            }
            Console.WriteLine(result);

            // 5
            int[] marks = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
            int total = marks.Sum();
            double avg = total / 5.0;
            double percentage = avg;
            Console.WriteLine("Total marks = " + total);
            Console.WriteLine("Average Marks = " + avg);
            Console.WriteLine("Percentage = " + percentage);

            // 6
            string str = Console.ReadLine();
            char[] arr = str.ToCharArray();
            Array.Reverse(arr);
            Console.WriteLine(new string(arr));

            // 7
            int numRev = int.Parse(Console.ReadLine());
            int revNum = 0;
            while (numRev > 0)
            {
                int digit = numRev % 10;
                revNum = revNum * 10 + digit;
                numRev /= 10;
            }
            Console.WriteLine(revNum);

            // 8
            int start = int.Parse(Console.ReadLine());
            int end = int.Parse(Console.ReadLine());
            for (int i = start; i <= end; i++)
            {
                bool isPrime = true;
                if (i < 2) isPrime = false;
                for (int j = 2; j * j <= i; j++)
                {
                    if (i % j == 0) { isPrime = false; break; }
                }
                if (isPrime) Console.Write(i + " ");
            }
            Console.WriteLine();

            // 9
            int dec = int.Parse(Console.ReadLine());
            string binary = "";
            int temp = dec;
            while (temp > 0)
            {
                binary = (temp % 2) + binary;
                temp /= 2;
            }
            Console.WriteLine(binary);

            // 10
            int[] p1 = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
            int[] p2 = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
            int[] p3 = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
            int area = p1[0] * (p2[1] - p3[1]) + p2[0] * (p3[1] - p1[1]) + p3[0] * (p1[1] - p2[1]);
            if (area == 0) Console.WriteLine("YES");
            else Console.WriteLine("NO");

            // 11
            int n11 = int.Parse(Console.ReadLine());
            for (int i = 0; i < n11; i++)
            {
                for (int j = 0; j < n11; j++)
                {
                    if (i == j) Console.Write("1 ");
                    else Console.Write("0 ");
                }
                Console.WriteLine();
            }

            // 12
            int[] arr12 = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
            Console.WriteLine(arr12.Sum());

            // 13
            int[] a13 = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
            int[] b13 = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
            int[] merged = a13.Concat(b13).ToArray();
            Array.Sort(merged);
            Console.WriteLine(string.Join(" ", merged));

            // 14
            int[] arr14 = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
            foreach (var group in arr14.GroupBy(x => x))
            {
                Console.WriteLine(group.Key + " occurs " + group.Count() + " times");
            }

            // 15
            int[] arr15 = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
            Console.WriteLine("Max = " + arr15.Max());
            Console.WriteLine("Min = " + arr15.Min());

            // 16
            int[] arr16 = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
            int max16 = arr16.Max();
            int second = arr16.Where(x => x != max16).Max();
            Console.WriteLine(second);

            // 17
            int[] arr17 = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
            int longest = 0;
            for (int i = 0; i < arr17.Length; i++)
            {
                for (int j = i + 1; j < arr17.Length; j++)
                {
                    if (arr17[i] == arr17[j])
                    {
                        int dist = j - i - 1;
                        if (dist > longest) longest = dist;
                    }
                }
            }
            Console.WriteLine(longest);

            // 18
            string line18 = Console.ReadLine();
            string[] words = line18.Split(' ');
            Array.Reverse(words);
            Console.WriteLine(string.Join(" ", words));

            // 19
            string[] dims = Console.ReadLine().Split();
            int r = int.Parse(dims[0]);
            int c = int.Parse(dims[1]);
            int[,] first = new int[r, c];
            int[,] second = new int[r, c];
            for (int i = 0; i < r; i++)
            {
                int[] row = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
                for (int j = 0; j < c; j++)
                {
                    first[i, j] = row[j];
                    second[i, j] = row[j];
                }
            }
            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < c; j++)
                {
                    Console.Write(second[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
    }
}
