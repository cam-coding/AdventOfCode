using AdventLibrary;

namespace aoc2026
{
    public class Day02 : ISolver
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
            long count = 0;

            var blah = "roygbv";
            var currentIndex = 0;

            for (var i = 0; i < lines[0].Length; i++)
            {
                var nextIndex = blah.IndexOf(lines[0][i]);
                count += GetDeltaIndex(blah, currentIndex, nextIndex);
                currentIndex = nextIndex;
            }
            return count;
        }

        private object Part2(bool isTest = false)
        {
            var input = new InputObjectCollection(_filePath);
            var lines = input.Lines;
            long count = 0;

            var pattern = "roygbv";
            var blah = "rvbgyo";
            var lastChar = 'r';

            foreach (var letter in blah)
            {
                var freq = lines[0].Count(letter);
                if (freq == 0)
                {
                    continue;
                }
                count += GetDeltaIndex(pattern, pattern.IndexOf(lastChar), pattern.IndexOf(letter));
                count += 6 * (freq - 1);
                lastChar = letter;
            }
            return count;
        }

        private int GetDeltaIndex(string myStr, int current, int next)
        {
            var delta = next - current;
            if (delta <= 0)
            {
                delta += myStr.Length;
            }
            return delta;
        }
    }
}