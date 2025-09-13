using System.Reflection.Metadata;
using System.Transactions;

internal class Program
{
    static void Main(string[] args)
    {
        //1 - Find the largest number of three and improve the next version
        Console.WriteLine("Enter the first number: ");
        int a = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter the second number: ");
        int b = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter the third number: ");
        int c = int.Parse(Console.ReadLine());
        Console.WriteLine("The max number is: ");
        Console.WriteLine(MaxOfThree(a,b,c));
        Console.WriteLine("Enter as many number as you want (separated by space): ");
        string input = Console.ReadLine();
        string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int[] num = Array.ConvertAll(parts, int.Parse);
        int max = MaxOfAtLeastOne(num);
        Console.WriteLine($"The max number is {max}");

        //2 - Calculate the factorial of a number (non-negative interger)
        Console.WriteLine("Enter a number to calculate factorial: ");
        int n = int.Parse(Console.ReadLine());
        Console.WriteLine(Factorial(n));

        //3 -  Takes a number as a parameter and checks whether the number is prime or not
        Console.WriteLine("Enter a number to check prime: ");
        int m = int.Parse(Console.ReadLine());
        Console.WriteLine(IsPrime(m));

        //4 - a) Print all prime numbers that less than a number (enter prompt keyboard)
        //    b) Print the first N prime numbers
        Console.WriteLine("Enter a number to print all primes less than: ");
        int limit = int.Parse(Console.ReadLine());
        PrimeLessThan(limit);
        Console.WriteLine("\nEnter a number to print the first N prime numbers: ");
        int p = int.Parse(Console.ReadLine());
        FirstNPrimeNumbers(p);

        //5 - Check whether the number is "Perfect" or not, print all perfect numbers less than 1000
        Console.WriteLine("\nEnter a number to check perfect: ");
        int q = int.Parse(Console.ReadLine());
        Console.WriteLine(IsPerfect(q));
        AllPerfectNumbers();

        //6 - Check whether a string is "Pangram" or not
        Console.WriteLine("\nEnter a word/a sentence to check pangram: ");
        string s = Console.ReadLine();
        Console.WriteLine(IsPangram(s));

    }
    static int MaxOfThree(int a, int b, int c)
    {
        return Math.Max(a, Math.Max(b, c));
    }
    static int MaxOfAtLeastOne(params int[]num)
    {
        if (num.Length == 0) throw new ArgumentException("At least one number required");
        int max = num[0];
        foreach (int i in num)
        {
            if (i > max) max = i;
        }
        return max;
    }
    static long Factorial(int n)
    {
        if (n < 0) throw new ArgumentException("Number must be non-negative interger");
        long result = 1;
        for (int i = 2; i <= n; i++)
        {
            result *= i;
        }    
        return result;
    }
    static bool IsPrime(int n)
    { 
        if (n <= 1) return false;
        if (n == 2) return true;
        for (int i = 2; i <= Math.Sqrt(n); i ++)
        {
            if(n % i == 0) return false;
        }
        return true;
    }
    static void PrimeLessThan(int limit)
    {
        Console.WriteLine($"Prime numbers less than {limit}: ");
        for (int i = 2; i < limit; i++)
        {
            if (IsPrime(i)) Console.Write(i + " ");
        }
    }
    static void FirstNPrimeNumbers(int n)
    {
        Console.WriteLine($"First {n} prime numbers: ");
        int count = 0;
        int num = 2;
        while (count < n)
        {
            if (IsPrime(num))
            {
                Console.Write(num + " ");
                count++;
            }
            num++;
        }
    }
    static bool IsPerfect(int n) 
    {
        int sum = 0;
        for (int i = 1; i <= n / 2; i++)
        {
            if ( n % i == 0)
            {
                sum += i;
            }
        }
        return sum == n && sum != 0;
    }
    static void AllPerfectNumbers()
    {
        Console.WriteLine("All perfect numbers less than 1000 are: ");
        for (int i = 1; i < 1000; i++)
        {
            if (IsPerfect(i)) Console.Write(i + " ");
        }
    }
    static bool IsPangram(string s)
    {
        s = s.ToLower();
        for (char c = 'a'; c <= 'z'; c++)
        {
            if (!s.Contains(c)) return false;
        }
        return true;
    }
}