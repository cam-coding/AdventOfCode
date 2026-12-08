using AdventLibrary;
using AdventLibrary.Extensions;

namespace aoc2026
{
    public class Day05 : ISolver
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
            //7150 too low
            var input = new InputObjectCollection(_filePath);
            var max = 3;

            var myFuncs = new List<Func<long, long>>()
            {
                AddTwo,
                AddThree,
                MultiplyFive,
                MultiplyNine,
                DivideThree,
                ConvertZeroToNine,
                ConvertOneToNine,
                Oct,
                Backspace,
            };

            Queue<State> q = new Queue<State>();
            var memo = new Dictionary<long, int>();

            q.Enqueue(new State(0, 0));
            memo.Add(0, 0);
            while (q.Count > 0)
            {
                var current = q.Dequeue();
                if (current.Presses == max)
                    continue;

                foreach (var fun in myFuncs)
                {
                    var output = fun(current.Num);
                    var presses = current.Presses + 1;
                    var memoPresses = max;

                    if (memo.TryGetValue(output, out memoPresses))
                    {
                        if (presses < memoPresses)
                        {
                            memo[output] = presses;
                            q.Enqueue(new State(output, presses));
                        }
                    }
                    else
                    {
                        memo.Add(output, presses);
                        q.Enqueue(new State(output, presses));
                    }
                }
            }

            var keys = memo.Keys.ToList();
            keys.Sort();

            return memo.Keys.Sum();
        }

        private object Part2(bool isTest = false)
        {
            var input = new InputObjectCollection(_filePath);

            var myFuncs = new List<Func<long, long>>()
            {
                AddTwo,
                AddThree,
                MultiplyFive,
                MultiplyNine,
                DivideThree,
                ConvertZeroToNine,
                ConvertOneToNine,
                Oct,
                Backspace,
            };

            Queue<State> q = new Queue<State>();
            var memo = new Dictionary<long, int>();

            q.Enqueue(new State(0, 0));
            while (q.Count > 0)
            {
                var current = q.Dequeue();
                if (current.Presses.ToString().Length > 4)
                    continue;

                foreach (var fun in myFuncs)
                {
                    var output = fun(current.Num);
                    var presses = current.Presses + 1;
                    var memoPresses = 0;

                    if (output.ToString().Length > 4)
                    {
                        continue;
                    }

                    if (memo.TryGetValue(output, out memoPresses))
                    {
                        if (presses < memoPresses)
                        {
                            memo[output] = presses;
                            q.Enqueue(new State(output, presses));
                        }
                    }
                    else
                    {
                        memo.Add(output, presses);
                        q.Enqueue(new State(output, presses));
                    }
                }
            }

            return memo.Keys.Sum();
        }

        private class State
        {
            public State(long num, int presses)
            {
                Num = num;
                Presses = presses;
            }

            public long Num { get; set; }

            public int Presses { get; set; }
        }

        private long AddTwo(long input)
        {
            var str = input.ToString() + 2;
            return long.Parse(str);
        }

        private long AddThree(long input)
        {
            var str = input.ToString() + 3;
            return long.Parse(str);
        }

        private long MultiplyFive(long input)
        {
            return input * 5;
        }

        private long MultiplyNine(long input)
        {
            return input * 9;
        }

        private long DivideThree(long input)
        {
            return input / 3;
        }

        private long ConvertZeroToNine(long input)
        {
            var str = input.ToString().Replace('0', '9');
            return long.Parse(str);
        }

        private long ConvertOneToNine(long input)
        {
            var str = input.ToString().Replace('1', '9');
            return long.Parse(str);
        }

        private long Oct(long input)
        {
            var str = Convert.ToString(input, 8);
            return long.Parse(str);
        }

        private long Backspace(long input)
        {
            var str = input.ToString().RemoveLastCharacter();
            if (str.IsEmpty())
            {
                str = "0";
            }
            return long.Parse(str);
        }
    }
}