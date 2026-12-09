using System;
using System.Text;


namespace FizzBuzzTask
{
    public class FizzBuzzDetector
    {
        private const int MinLength = 7;
        private const int MaxLength = 100;
        public FizzBuzzResult GetOverLappings(string input)
        {

            Validate(input);

            var result = new StringBuilder();

            int count = 0;
            int wordIndex = 0;

            int i = 0;

            while (i < input.Length)
            {
                if (char.IsLetterOrDigit(input[i]))
                {
                    int start = i;

                    // to know the start and the end of the word
                    while(i<input.Length && (char.IsLetterOrDigit(input[i]) ||
                        (input[i] == '\'' &&
                         i > start &&
                         i + 1 < input.Length &&
                         char.IsLetterOrDigit(input[i + 1]))))
                    {
                        i++;
                    }
                    wordIndex++;

                    if(wordIndex % 15 == 0)
                    {
                        result.Append("FizzBuzz");
                        count++;
                    }
                    else if(wordIndex % 5 == 0)
                    {
                        result.Append("Buzz");
                        count++;
                    }
                    else if (wordIndex % 3 == 0)
                    {
                        result.Append("Fizz");
                        count++;
                    }
                    else
                    {
                        result.Append(input, start, i - start);
                    }
                }
                else
                {
                    result.Append(input[i]);
                    i++;
                }
            }

            return new FizzBuzzResult(
                    result.ToString(),
                    count
                );
        }


        // check if the input is null or out of range
        private static void Validate(string input)
        {
            if (input == null)
            {
                throw new ArgumentNullException(
                    nameof(input),
                    "Input cannot be null.");
            }

            if (input.Length < MinLength || input.Length > MaxLength)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(input),
                    $"Input length must be between {MinLength} and {MaxLength} characters.");
            }
        }
    }
}
