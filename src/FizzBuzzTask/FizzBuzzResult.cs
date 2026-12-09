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

        public int Count { get; }

        public FizzBuzzResult(
           string res,
           int count)
        {
            Output = res;
            Count=count;
        }

    }
}
