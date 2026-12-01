using AdventLibrary;

namespace aoc2026
{
    public class Day01 : ISolver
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
            var numbers = input.Longs;

            var itemsCounted = numbers.CountBy(x => x);
            var sorted = from item in itemsCounted orderby item.Value descending select item;
            var answer = sorted.ElementAt(0).Key * sorted.ElementAt(1).Key * sorted.ElementAt(2).Key;
            return answer;
        }

        private object Part2(bool isTest = false)
        {
            var input = new InputObjectCollection(_filePath);
            var numbers = input.Longs;

            var itemsCounted = numbers.CountBy(x => x);
            var sorted = from item in itemsCounted orderby item.Value ascending select item;
            var answer = sorted.ElementAt(0).Key * sorted.ElementAt(1).Key * sorted.ElementAt(2).Key;
            return answer;
        }
    }
}