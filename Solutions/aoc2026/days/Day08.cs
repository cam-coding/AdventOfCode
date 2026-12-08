using AdventLibrary;
using AdventLibrary.Extensions;

namespace aoc2026
{
    public class Day08 : ISolver
    {
        private string _filePath;
        private char[] _delimiterChars = { ' ', ',', '.', ':', '-', '>', '<', '+', '=', '\t' };
        public Solution Solve(string filePath, bool isTest = false)
        {
            _filePath = filePath;
            var solution = new Solution();
            solution.Part1 = Part1(isTest);
            solution.Part2 = Part2(isTest);
            return solution;
        }

        private object Part1(bool isTest = false)
        {
            var input = new InputObjectCollection(_filePath);
            var lines = input.Lines;
            var str = lines[0].Split(_delimiterChars).Last();
            var start = lines[1].GetLongsFromString().First();
            var length = lines[2].GetLongsFromString().First();
            var current = 1;

            while (str.Length < start + length)
            {
                var rev = str.Substring(current - 1, current).ReverseString();
                str += rev;
                current++;
            }
            return str.Substring(((int)start - 1), (int)length);
        }

        private object Part2(bool isTest = false)
        {
            var input = new InputObjectCollection(_filePath);
            var lines = input.Lines;
            var str = lines[0].Split(_delimiterChars).Last();
            var strLength = str.Length;
            var start = lines[1].GetLongsFromString().First() + 100000000000000;
            //var start = lines[1].GetLongsFromString().First();
            var length = lines[2].GetLongsFromString().First();
            long finalIteration = 1;
            long num = str.Length;

            while (num < start)
            {
                num += finalIteration;
                finalIteration++;
            }

            var indexes = new List<long>();

            for (var i = 0; i < length; i++)
            {
                indexes.Add(start - 1 + i);
            }

            var answer = string.Empty;

            foreach (var index in indexes)
            {
                var currentIndex = index;
                var iteration = finalIteration;
                while (currentIndex >= str.Length)
                {
                    while (GetLength(strLength, iteration) > currentIndex)
                    {
                        iteration--;
                    }
                    iteration++;
                    var currentLength = GetLength(strLength, iteration);
                    var delta = currentLength - 1 - currentIndex;
                    currentIndex = (iteration - 1) + delta;
                }
                answer += str[(int)currentIndex];
            }

            return answer;
        }

        private long GetLength(long startingLength, long iteration)
        {
            return startingLength + (iteration * (iteration + 1) / 2);
        }
    }
}