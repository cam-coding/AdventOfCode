using AdventLibrary;
using AdventLibrary.Helpers.Grids;

namespace aoc2026
{
    public class Day03 : ISolver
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
            var numbers = input.Longs;
            var longLines = input.LongLines;
            var nodes = input.GraphDirected;
            var grid = input.GridChar;
            var gridStart = new GridLocation<int>(0, 0);
            long total = 1000000;
            long count = 0;
            long number = input.Long;

            var trees = grid.GetAllLocationWhereCellEqualsValue('#');

            for (var y = 0; y < grid.Height; y++)
            {
                var rowTrees = trees.Where(x => x.Y == y).ToList();
                for (var i = 0; i < rowTrees.Count(); i++)
                {
                    for (var j = i + 1; j < rowTrees.Count(); j++)
                    {
                        var delta = rowTrees[j].X - rowTrees[i].X;
                        if (y + delta >= grid.Height)
                        {
                            break;
                        }
                        if ((grid.Get(rowTrees[i].X, y + delta) == '#') &&
                        (grid.Get(rowTrees[j].X, y + delta) == '#'))
                        {
                            count++;
                        }
                    }
                }
            }
            return count;
        }

        private object Part2(bool isTest = false)
        {
            var input = new InputObjectCollection(_filePath);
            var grid = input.GridChar;
            long count = 0;

            var trees = grid.GetAllLocationWhereCellEqualsValue('#');

            foreach (var tree in trees)
            {
                var x = tree.X;
                var y = tree.Y;
                var maxX = Math.Max(tree.X, (grid.Width - 1) - tree.X);
                var maxY = Math.Max(tree.Y, (grid.Height - 1) - tree.Y);

                for (var deltaX = 1; deltaX <= maxX; deltaX++)
                {
                    for (var deltaY = 0; deltaY <= maxY; deltaY++)
                    {
                        var locations = new List<GridLocation<int>>();
                        locations.Add(new GridLocation<int>(x, y));
                        locations.Add(new GridLocation<int>(x + deltaX, y + deltaY));
                        locations.Add(new GridLocation<int>(x + (deltaX - deltaY), y + deltaY + deltaX));
                        locations.Add(new GridLocation<int>(x - deltaY, y + deltaX));

                        if (locations.All(x => grid.WithinGrid(x)) && locations.All(x => grid.Get(x) == '#'))
                        {
                            count++;
                        }
                    }
                }
            }

            return count;
        }
    }
}