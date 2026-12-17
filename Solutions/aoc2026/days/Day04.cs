using AdventLibrary;
using AdventLibrary.Extensions;

namespace aoc2026
{
    public class Day04 : ISolver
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

            foreach (var line in lines)
            {
                var dict = new Dictionary<char, List<int>>();
                var allPositions = new List<int>();
                for (var i = 0; i < line.Length; i++)
                {
                    if (line[i] != '?')
                    {
                        dict.AddToList(line[i], i);
                        allPositions.Add(i);
                    }
                }

                var cleanLine = line.Replace("?", string.Empty);

                var unique = cleanLine.ToCharArray().Distinct().Count();
                if (unique == 0)
                {
                    count += 1;
                    continue;
                }

                for (var i = unique; i <= line.Length; i++)
                {
                    var taken = new Dictionary<int, char>();
                    var valid = true;

                    var allRemainders = GetSpecialList(dict, i);
                    if (!allRemainders.AllItemsUnique())
                    {
                        foreach (var pair in dict)
                        {
                            var remainders = pair.Value.Select(x => x % i).ToList();
                            if (remainders.AllItemsSame())
                            {
                                if (!taken.TryAdd(remainders[0], pair.Key))
                                {
                                    valid = false;
                                    break;
                                }
                            }
                            else
                            {
                                valid = false;
                                break;
                            }
                        }
                    }

                    if (valid)
                    {
                        var val = i;
                        count += val;
                        break;
                    }

                }
            }
            return count;
        }

        private object Part2(bool isTest = false)
        {
            var input = new InputObjectCollection(_filePath);
            var line = input.Text.Replace("\n", string.Empty);
            long count = 0;
            var dict = new Dictionary<char, List<int>>();
            var allPositions = new List<int>();
            for (var i = 0; i < line.Length; i++)
            {
                if (line[i] != '?')
                {
                    dict.AddToList(line[i], i);
                    allPositions.Add(i);
                }
            }

            var cleanLine = line.Replace("?", string.Empty);

            var unique = cleanLine.ToCharArray().Distinct().Count();

            for (var i = unique; i <= line.Length; i++)
            {
                var taken = new Dictionary<int, char>();
                var valid = true;

                var allRemainders = GetSpecialList(dict, i);
                if (!allRemainders.AllItemsUnique())
                {
                    foreach (var pair in dict)
                    {
                        var remainders = pair.Value.Select(x => x % i).ToList();
                        if (remainders.AllItemsSame())
                        {
                            if (!taken.TryAdd(remainders[0], pair.Key))
                            {
                                valid = false;
                                break;
                            }
                        }
                        else
                        {
                            valid = false;
                            break;
                        }
                    }
                }

                if (valid)
                {
                    var val = i;
                    count += val;
                    break;
                }

            }
            return count;
        }

        private List<int> GetSpecialList(Dictionary<char, List<int>> dict, int num)
        {
            var listy = new List<int>();

            foreach (var positions in dict.Values)
            {
                listy = listy.Concat(positions.Select(x => x % num).Distinct()).ToList();
            }

            return listy;
        }
    }
}