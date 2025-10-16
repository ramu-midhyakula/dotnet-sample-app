// create a basic programs like factorial, fibonacci, prime number check etc.
using System;
using System.Collections.Generic;
using SimpleAPP.Controllers;
using Microsoft.AspNetCore.Mvc;
namespace Services
{
    public class SimpleService
    {
        public int Factorial(int n)
        {
            if (n < 0) throw new ArgumentException("Negative numbers are not allowed.");
            if (n == 0 || n == 1) return 1;
            return n * Factorial(n - 1);
        }

        public int Fibonacci(int n)
        {
            if (n < 0) throw new ArgumentException("Negative numbers are not allowed.");
            if (n == 0) return 0;
            if (n == 1) return 1;
            return Fibonacci(n - 1) + Fibonacci(n - 2);
        }

        public bool IsPrime(int n)
        {
            if (n <= 1) return false;
            for (int i = 2; i <= Math.Sqrt(n); i++)
            {
                if (n % i == 0) return false;
            }
            return true;
        }
    }

}