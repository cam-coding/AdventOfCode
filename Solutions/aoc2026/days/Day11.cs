using AdventLibrary;
using AdventLibrary.Helpers.Grids;

namespace aoc2026
{
    public class Day11 : ISolver
    {
        private string _filePath;
        private char[] _delimiterChars = { ' ', ',', '.', ':', '+', '=', '\t' };

        private List<Command> _commands = new List<Command>();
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
            var numbers = input.Longs;
            var longLines = input.LongLines;
            var nodes = input.GraphDirected;
            var grid = input.GridChar;
            var gridStart = new GridLocation<int>(0, 0);
            long total = 1000000;
            long count = 0;
            long number = input.Long;

            for (var i = 0; i < lines.Count; i++)
            {
                var tokens = lines[i].Split(_delimiterChars, StringSplitOptions.RemoveEmptyEntries);
                var longs = lines[i].GetLongsWithNegativesFromString();
                Func<long, long> adjustment;
                Func<long, long> invertedAdjustment;
                Func<long, bool> condition;
                var emptyCondition = false;
                if (tokens[1].Equals("acc"))
                {
                    adjustment = (x => x + longs[0]);
                    invertedAdjustment = (x => x - longs[0]);
                }
                else
                {
                    adjustment = (x => longs[0] - x);
                    invertedAdjustment = (x => longs[0] - x);
                }
                if (lines[i].Contains("if"))
                {
                    if (lines[i].Contains('<'))
                    {
                        condition = (x => x < longs[1]);
                    }
                    else
                    {
                        condition = (x => x > longs[1]);
                    }
                }
                else
                {
                    condition = (x => true);
                    emptyCondition = true;
                }
                _commands.Add(new Command(condition, emptyCondition, adjustment, invertedAdjustment));
            }

            long acc = 2026;
            foreach (var command in _commands)
            {
                acc = command.Run(acc);
            }
            return acc;
        }

        private object Part2(bool isTest = false)
        {
            var reverseCommands = _commands.ToList();
            reverseCommands.Reverse();
            var currentValues = new HashSet<long>() { 2026 };
            var myCount = 0;
            foreach (var command in reverseCommands)
            {
                currentValues = command.Reverse(currentValues);
                myCount++;
            }
            return currentValues.Count;
        }

        private class Command
        {
            private Func<long, bool> _condition;
            private Func<long, long> _adjustment;
            private Func<long, long> _invertedAdjustment;
            private bool _emptyCondition;

            public Command(
            Func<long, bool> condition,
            bool emptyCondition,
            Func<long, long> adjustment,
            Func<long, long> invertedAdjustment)
            {
                _condition = condition;
                _adjustment = adjustment;
                _invertedAdjustment = invertedAdjustment;
                _emptyCondition = emptyCondition;
            }

            public long Run(long acc)
            {
                if (_emptyCondition || _condition(acc))
                {
                    return _adjustment(acc);
                }
                return acc;
            }

            public HashSet<long> Reverse(HashSet<long> outValues)
            {
                var answer = new HashSet<long>();
                foreach (var val in outValues)
                {
                    var inputBeforeAdjustment = _invertedAdjustment(val);
                    if (_emptyCondition)
                    {
                        if (inputBeforeAdjustment >= int.MinValue && inputBeforeAdjustment <= int.MaxValue)
                        {
                            answer.Add(inputBeforeAdjustment);
                            continue;
                        }
                    }
                    var neutralValue = val;

                    // assume input = output, if the condition failed then this command didn't run
                    if (!_condition(neutralValue))
                    {
                        answer.Add(neutralValue);
                    }

                    // assume input != output, if the condition passed then the command did run
                    // and adjust the input to form the output.
                    if (_condition(inputBeforeAdjustment))
                    {
                        if (inputBeforeAdjustment >= int.MinValue && inputBeforeAdjustment <= int.MaxValue)
                        {
                            answer.Add(inputBeforeAdjustment);
                        }
                    }
                }
                return answer;
            }
        }
    }
}