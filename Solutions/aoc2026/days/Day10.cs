using AdventLibrary;
using AdventLibrary.Helpers.Grids;

namespace aoc2026
{
    public class Day10 : ISolver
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
            var start = 0;
            var end = 0;

            var grids = new List<List<GridObject<char>>>();

            for (var i = 0; i < lines.Count; i++)
            {
                if (lines[i].Equals(string.Empty))
                {
                    end = i - 1;
                    var regionGrid = GridHelper.GenerateGridFromGrid(grid, 0, grid.GetRow(end).Count, start, end - start + 1);

                    var regionStart = 0;
                    var regionGridList = new List<GridObject<char>>();
                    for (var x = 1; x < regionGrid.Width; x++)
                    {
                        if (regionGrid.GetColumn(x).All(v => v == '#'))
                        {
                            regionGridList.Add(GridHelper.GenerateGridFromGrid(grid, regionStart, x - regionStart + 1, start, regionGrid.Height));
                            regionStart = x;
                        }
                    }

                    grids.Add(regionGridList);
                    start = i + 1;
                }
            }

            end = lines.Count - 1;
            var regionGrid2 = GridHelper.GenerateGridFromGrid(grid, 0, grid.GetRow(end).Count, start, end - start + 1);

            var regionStart2 = 0;
            var regionGridList2 = new List<GridObject<char>>();
            for (var x = 1; x < regionGrid2.Width; x++)
            {
                if (regionGrid2.GetColumn(x).All(v => v == '#'))
                {
                    regionGridList2.Add(GridHelper.GenerateGridFromGrid(grid, regionStart2, x - regionStart2 + 1, start, regionGrid2.Height));
                    regionStart2 = x;
                }
            }

            grids.Add(regionGridList2);

            foreach (var line in lines)
            {
                for (var i = 0; i < 0; i++)
                {
                    for (var j = 0; j < 0; j++)
                    {

                    }
                }
            }
            return count;
        }

        private object Part2(bool isTest = false)
        {
            return 0;
        }
    }
}