using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FizzBuzzTask
{
    public class FizzBuzzResult
    {
        public string Output { get; }
        public int FizzCount { get; }
        public int BuzzCount { get; }
        public int FizzBuzzCount { get; }

        public int Count => FizzBuzzCount + FizzCount + BuzzCount;

        public FizzBuzzResult(
           string res,
           int fizzCount,
           int buzzCount,
           int fizzBuzzCount)
        {
            Output = res;
            FizzCount = fizzCount;
            BuzzCount = buzzCount;
            FizzBuzzCount = fizzBuzzCount;
        }

    }
}
