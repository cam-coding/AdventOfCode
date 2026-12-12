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

        /*
        private object Part2b(bool isTest = false)
        {
            if (isTest)
                return 40;
            _commands = new List<Command>();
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

            long minPossible = int.MinValue;
            long maxPossible = int.MaxValue;

            for (var i = 0; i < lines.Count; i++)
            {
                var tokens = lines[i].Split(_delimiterChars, StringSplitOptions.RemoveEmptyEntries);
                var longs = lines[i].GetLongsWithNegativesFromString();
                Func<long, long> adjustment;
                Func<long, long> invertedAdjustment;
                Func<long, bool> condition;
                var emptyCondition = false;
                var pruning = true;
                var containsIf = lines[i].Contains("if");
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
                if (containsIf)
                {
                    if (lines[i].Contains('<'))
                    {
                        if (pruning && maxPossible >= longs[1] && minPossible >= longs[1])
                        {
                            //skip this command, it will never be possible
                            continue;
                        }
                        else
                        {
                            // condition always true
                            if (pruning && maxPossible < longs[1] && minPossible < longs[1])
                            {
                                minPossible = adjustment(minPossible);
                                maxPossible = adjustment(maxPossible);
                                _commands.Add(new Command((x => true), true, adjustment, invertedAdjustment));
                                continue;
                            }
                            else
                            {
                                pruning = false;
                            }
                        }
                        condition = (x => x < longs[1]);
                    }
                    else
                    {
                        if (pruning && maxPossible <= longs[1] && minPossible <= longs[1])
                        {
                            //skip this command, it will never be possible
                            continue;
                        }
                        else
                        {
                            // condition always true
                            if (pruning && maxPossible > longs[1] && minPossible > longs[1])
                            {
                                minPossible = adjustment(minPossible);
                                maxPossible = adjustment(maxPossible);
                                _commands.Add(new Command((x => true), true, adjustment, invertedAdjustment));
                                continue;
                            }
                            else
                            {
                                pruning = false;
                            }
                        }
                        condition = (x => x > longs[1]);
                    }
                }
                else
                {
                    minPossible = adjustment(minPossible);
                    maxPossible = adjustment(maxPossible);
                    condition = (x => true);
                    emptyCondition = true;
                }
                _commands.Add(new Command(condition, emptyCondition, adjustment, invertedAdjustment));
            }
        }
        */

        private object Part2(bool isTest = false)
        {
            _commands = new List<Command>();
            var input = new InputObjectCollection(_filePath);
            var lines = input.Lines;
            var linesLength = lines.Count;
            var answer = 0;

            var priorityQueue = new PriorityQueue<Range, int>();
            priorityQueue.Enqueue(new Range(0, int.MaxValue, int.MinValue), linesLength - 0);

            while (priorityQueue.Count > 0)
            {
                var current = priorityQueue.Dequeue();
                for (var i = current.Level; i < lines.Count; i++)
                {
                    var tokens = lines[i].Split(_delimiterChars, StringSplitOptions.RemoveEmptyEntries);
                    var longs = lines[i].GetLongsWithNegativesFromString();
                    Func<long, long> adjustment;
                    var containsIf = lines[i].Contains("if");
                    var line = lines[i];

                    if (tokens[1].Equals("acc"))
                    {
                        adjustment = (x => x + longs[0]);
                    }
                    else
                    {
                        adjustment = (x => longs[0] - x);
                    }

                    if (containsIf)
                    {
                        var minEnd = Math.Min(current.End1, current.End2);
                        var maxEnd = Math.Max(current.End1, current.End2);
                        var keyValue = longs[1];


                        if (line.Contains('<'))
                        {
                            // always true
                            if (minEnd < keyValue && maxEnd < keyValue)
                            {
                                current.End1 = adjustment(current.End1);
                                current.End2 = adjustment(current.End2);
                                continue;
                            }
                            // always false
                            else if (minEnd >= keyValue && maxEnd >= keyValue)
                            {
                                continue;
                            }
                            // we have to split our range
                            else
                            {
                                //true section
                                var trueRange = new Range(i + 1, adjustment(minEnd), adjustment(keyValue - 1));
                                priorityQueue.Enqueue(trueRange, linesLength - trueRange.Level);
                                // we keep going with the false value
                                current.End1 = keyValue;
                                current.End2 = maxEnd;
                                continue;
                            }
                        }
                        else if (line.Contains('>'))
                        {
                            // always true
                            if (minEnd > keyValue && maxEnd > keyValue)
                            {
                                current.End1 = adjustment(current.End1);
                                current.End2 = adjustment(current.End2);
                                continue;
                            }
                            // always false
                            else if (minEnd <= keyValue && maxEnd <= keyValue)
                            {
                                continue;
                            }
                            // we have to split our range
                            else
                            {
                                //true section
                                var trueRange = new Range(i + 1, adjustment(maxEnd), adjustment(keyValue + 1));

                                current.End1 = minEnd;
                                current.End2 = keyValue;
                                continue;
                            }
                        }
                        else
                        {
                            throw new Exception();
                        }
                    }
                    else
                    {
                        current.End1 = adjustment(current.End1);
                        current.End2 = adjustment(current.End2);
                    }
                }
                var minEnd2 = Math.Min(current.End1, current.End2);
                var maxEnd2 = Math.Max(current.End1, current.End2);

                if (minEnd2 <= 2026 && 2026 <= maxEnd2)
                {
                    answer++;
                }
            }


            return answer;
        }

        private class Range
        {
            public Range(int level, long end1, long end2)
            {
                Level = level;
                End1 = end1;
                End2 = end2;
            }
            public int Level;
            public long End1;
            public long End2;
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