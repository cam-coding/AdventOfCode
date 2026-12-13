using AdventLibrary;
using AdventLibrary.Helpers.Grids;

namespace aoc2026
{
    public class Day11 : ISolver
    {
        private string _filePath;
        private char[] _delimiterChars = { ' ', ',', '.', ':', '+', '=', '\t' };

        private List<Command> _commands = new List<Command>();

        private Dictionary<int, List<long>> _longs = new Dictionary<int, List<long>>();
        private Dictionary<int, bool> _containsIf = new Dictionary<int, bool>();
        private Dictionary<int, bool> _containsLessThan = new Dictionary<int, bool>();
        private Dictionary<int, Func<long, long>> _adjustments = new Dictionary<int, Func<long, long>>();
        private Dictionary<MemoKey, long> _memo = new Dictionary<MemoKey, long>();
        private int _maxLevel;
        private readonly record struct MemoKey(long end1, long end2, int level);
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
            _maxLevel = lines.Count;

            for (var i = 0; i < lines.Count; i++)
            {
                var token = lines[i].Split(_delimiterChars, StringSplitOptions.RemoveEmptyEntries)[1];
                _longs.Add(i, lines[i].GetLongsWithNegativesFromString());
                _containsIf.Add(i, lines[i].Contains("if"));
                _containsLessThan.Add(i, lines[i].Contains("<"));

                var blah = _longs[i][0];

                if (token.Equals("acc"))
                {
                    _adjustments.Add(
                    i,
                    (x =>
                    x + blah));
                }
                else
                {
                    _adjustments.Add(i, (x => blah - x));
                }
            }
            return Recursion(new Range(0, long.MinValue / 4, long.MaxValue / 4));
            // return Recursion(new Range(0, int.MinValue, int.MaxValue));
        }

        private long Recursion(Range current)
        {
            var minEnd = Math.Min(current.End1, current.End2);
            var maxEnd = Math.Max(current.End1, current.End2);
            long answer = 0;
            var level = current.Level;

            if (level == _maxLevel)
            {
                return minEnd <= 2026 && 2026 <= maxEnd ? 1 : 0;
            }

            var myKey = new MemoKey(
                minEnd,
                maxEnd,
                current.Level);

            if (_memo.ContainsKey(myKey))
            {
                return _memo[myKey];
            }

            if (_containsIf[level])
            {
                var keyValue = _longs[level][1];
                if (_containsLessThan[level])
                {
                    // always true
                    if (maxEnd < keyValue)
                    {
                        current.End1 = _adjustments[level](current.End1);
                        current.End2 = _adjustments[level](current.End2);
                    }
                    // always false
                    else if (minEnd >= keyValue)
                    {
                    }
                    // we have to split our range
                    else
                    {
                        //true section
                        var trueRange = new Range(
                        level + 1,
                        _adjustments[level](minEnd),
                        _adjustments[level](keyValue - 1));
                        answer += Recursion(trueRange);
                        // we keep going with the false value
                        current.End1 = keyValue;
                        current.End2 = maxEnd;
                    }
                }
                else
                {
                    // always true
                    if (minEnd > keyValue)
                    {
                        current.End1 = _adjustments[level](current.End1);
                        current.End2 = _adjustments[level](current.End2);
                    }
                    // always false
                    else if (maxEnd <= keyValue)
                    {
                    }
                    // we have to split our range
                    else
                    {
                        //true section
                        var trueRange = new Range(
                        level + 1,
                        _adjustments[level](keyValue + 1),
                        _adjustments[level](maxEnd));
                        answer += Recursion(trueRange);

                        current.End1 = minEnd;
                        current.End2 = keyValue;
                    }
                }
            }
            else
            {
                current.End1 = _adjustments[level](current.End1);
                current.End2 = _adjustments[level](current.End2);
            }


            current.Level++;
            answer += Recursion(new Range(current.Level, current.End1, current.End2));

            _memo.Add(myKey, answer);

            return answer;
        }


        private object Part2c(bool isTest = false)
        {
            _commands = new List<Command>();
            var input = new InputObjectCollection(_filePath);
            var lines = input.Lines;
            var linesLength = lines.Count;
            var answer = 0;
            long tried = 0;

            var tokens = new Dictionary<int, string>();
            var longs = new Dictionary<int, List<long>>();
            var containsIf = new Dictionary<int, bool>();
            var containsLessThan = new Dictionary<int, bool>();
            var adjustmentValues = new Dictionary<int, long>();
            var adjustmentTypeOne = new Dictionary<int, bool>();

            for (var i = 0; i < lines.Count; i++)
            {
                tokens.Add(i, lines[i].Split(_delimiterChars, StringSplitOptions.RemoveEmptyEntries)[1]);
                longs.Add(i, lines[i].GetLongsWithNegativesFromString());
                containsIf.Add(i, lines[i].Contains("if"));
                containsLessThan.Add(i, lines[i].Contains("<"));

                adjustmentValues.Add(i, longs[i][0]);
                if (tokens[i].Equals("acc"))
                {
                    adjustmentTypeOne.Add(i, true);
                }
                else
                {
                    adjustmentTypeOne.Add(i, false);
                }
            }

            var priorityQueue = new PriorityQueue<Range, int>();
            priorityQueue.Enqueue(new Range(0, int.MaxValue, int.MinValue), linesLength - 0);

            var memo = new Dictionary<MemoKey, bool>();

            while (priorityQueue.Count > 0)
            {
                var current = priorityQueue.Dequeue();
                var myKey = new MemoKey(
                Math.Min(current.End1, current.End2),
                Math.Min(current.End1, current.End2),
                current.Level);

                if (memo.ContainsKey(myKey))
                {
                    if (memo[myKey])
                    {
                        answer++;
                    }
                    continue;
                }
                for (var i = current.Level; i < lines.Count; i++)
                {
                    if (containsIf[i])
                    {
                        var minEnd = Math.Min(current.End1, current.End2);
                        var maxEnd = Math.Max(current.End1, current.End2);
                        var keyValue = longs[i][1];


                        if (containsLessThan[i])
                        {
                            // always true
                            if (maxEnd < keyValue)
                            {
                                current.End1 = adjustment(adjustmentTypeOne[i], current.End1, adjustmentValues[i]);
                                current.End2 = adjustment(adjustmentTypeOne[i], current.End2, adjustmentValues[i]);
                                continue;
                            }
                            // always false
                            else if (minEnd >= keyValue)
                            {
                                continue;
                            }
                            // we have to split our range
                            else
                            {
                                //true section
                                var trueRange = new Range(
                                i + 1,
                                adjustment(adjustmentTypeOne[i], minEnd, adjustmentValues[i]),
                                adjustment(adjustmentTypeOne[i], keyValue - 1, adjustmentValues[i]));
                                priorityQueue.Enqueue(trueRange, linesLength - trueRange.Level);
                                // we keep going with the false value
                                current.End1 = keyValue;
                                current.End2 = maxEnd;
                                continue;
                            }
                        }
                        else
                        {
                            // always true
                            if (minEnd > keyValue)
                            {
                                current.End1 = adjustment(adjustmentTypeOne[i], current.End1, adjustmentValues[i]);
                                current.End2 = adjustment(adjustmentTypeOne[i], current.End2, adjustmentValues[i]);
                                continue;
                            }
                            // always false
                            else if (maxEnd <= keyValue)
                            {
                                continue;
                            }
                            // we have to split our range
                            else
                            {
                                //true section
                                var trueRange = new Range(
                                i + 1,
                                adjustment(adjustmentTypeOne[i], maxEnd, adjustmentValues[i]),
                                adjustment(adjustmentTypeOne[i], keyValue + 1, adjustmentValues[i]));
                                priorityQueue.Enqueue(trueRange, linesLength - trueRange.Level);

                                current.End1 = minEnd;
                                current.End2 = keyValue;
                                continue;
                            }
                        }
                    }
                    else
                    {
                        current.End1 = adjustment(adjustmentTypeOne[i], current.End1, adjustmentValues[i]);
                        current.End2 = adjustment(adjustmentTypeOne[i], current.End2, adjustmentValues[i]);
                    }
                }
                var minEnd2 = Math.Min(current.End1, current.End2);
                var maxEnd2 = Math.Max(current.End1, current.End2);

                var valid = minEnd2 <= 2026 && 2026 <= maxEnd2;
                if (valid)
                {
                    answer++;
                }
                tried++;

                memo.Add(myKey, valid);
            }


            return answer;
        }

        private long adjustment(bool typeOne, long acc, long adjustmentValue)
        {
            if (typeOne)
            {
                return acc + adjustmentValue;
            }
            return adjustmentValue - acc;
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