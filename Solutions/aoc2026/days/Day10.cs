using AdventLibrary;
using AdventLibrary.Helpers.Grids;
using AdventLibrary.PathFinding;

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
            var grid = input.GridChar;
            var lines = input.Lines;
            var start = 0;
            var end = 0;
            long count = 1;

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

            foreach (var gridLine in grids)
            {
                var rowValue = 0;
                foreach (var singleGrid in gridLine)
                {
                    rowValue += DijkstraWrapperPart1(singleGrid);
                }
                count *= rowValue;
            }
            return count;
        }

        private object Part2(bool isTest = false)
        {
            return 0;
        }
        public int DijkstraWrapperPart1(GridObject<char> grid)
        {
            var startLocation = grid.GetFirstLocationWhereCellEqualsValue('@');
            var endLocation = grid.GetFirstLocationWhereCellEqualsValue('S');

            Func<GridLocation<int>, List<GridLocation<int>>> NeighboursFunc = (node) =>
            {
                var neighbours = new List<GridLocation<int>>();
                foreach (var edge in grid.GetOrthogonalNeighbours(node))
                {
                    // remove any edges where the height difference is too great
                    if (grid.Get(edge) != '#')
                    {
                        neighbours.Add(edge);
                    }
                }
                return neighbours;
            };
            Func<GridLocation<int>, GridLocation<int>, int> WeightFunc = (current, neigh) =>
            {
                return 1;
            };

            Func<GridLocation<int>, bool> GoalFunc = (current) =>
            {
                return current == endLocation;
            };
            var res = Dijkstra<GridLocation<int>>.SearchEverywhere(startLocation, NeighboursFunc, WeightFunc, GoalFunc);
            return res[endLocation].Distance;
        }

        public Dictionary<GridLocation<int>, (int Distance, List<GridLocation<int>> Path)> DijkstraWrapperPart2(GridObject<char> grid)
        {
            var startLocation = grid.GetFirstLocationWhereCellEqualsValue('@');
            var endLocation = grid.GetFirstLocationWhereCellEqualsValue('S');

            Func<GridLocation<int>, List<GridLocation<int>>> NeighboursFunc = (node) =>
            {
                var neighbours = new List<GridLocation<int>>();
                foreach (var edge in grid.GetOrthogonalNeighbours(node))
                {
                    // remove any edges where the height difference is too great
                    if (grid.Get(edge) != '#')
                    {
                        neighbours.Add(edge);
                    }
                }
                return neighbours;
            };
            Func<GridLocation<int>, GridLocation<int>, int> WeightFunc = (current, neigh) =>
            {
                return 1;
            };

            Func<GridLocation<int>, bool> GoalFunc = (current) =>
            {
                return current == startLocation;
            };
            var res = Dijkstra<GridLocation<int>>.SearchEverywhere(endLocation, NeighboursFunc, WeightFunc, GoalFunc);
            return res;
        }
    }
}