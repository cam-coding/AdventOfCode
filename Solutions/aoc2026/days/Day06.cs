using AdventLibrary;
using AdventLibrary.Extensions;
using AdventLibrary.Helpers;
using AdventLibrary.Helpers.Grids;

namespace aoc2026
{
    public class Day06 : ISolver
    {
        private string _filePath;
        private char[] _delimiterChars = { ' ', ',', '.', ':', '-', '>', '<', '+', '=', '\t' };

        private Dictionary<int, List<int>> _outsideGraph;
        private bool _goalAchieved;
        private List<int> _goalPath;
        private HashSet<int> _visited;

        private HashSet<int> _placedInGrid;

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
            return 0;
            var input = new InputObjectCollection(_filePath);
            var lines = input.Lines;

            var possible = input.GraphUndirected.Keys.ToHashSet();
            var bad = new HashSet<string>();

            foreach (var pos in possible)
            {
                if (input.GraphUndirected[pos].Count < 4)
                {
                    bad.Add(pos);
                    possible.Remove(pos);
                }
            }

            while (possible.Count > 1)
            {
                var newPossible = possible.ToHashSet();
                var newBad = bad.ToHashSet();
                foreach (var pos in possible)
                {
                    if (input.GraphUndirected[pos].Any(x => bad.Contains(x)))
                    {
                        newPossible.Remove(pos);
                        newBad.Add(pos);
                    }
                }

                possible = newPossible.ToHashSet();
                bad = newBad.ToHashSet();
            }

            return possible.First();
        }

        private object Part2(bool isTest = false)
        {
            if (isTest)
            {
                return 0;
            }
            _placedInGrid = new HashSet<int>();
            var middleId = 1365;
            var input = new InputObjectCollection(_filePath);
            var lines = input.Lines;

            var graph = input.GraphUndirected.ToDictionary(y => int.Parse(y.Key), y => y.Value.Select(z => int.Parse(z)).ToList());
            var keys = graph.Keys.ToHashSet();
            var bad = new HashSet<string>();

            var baseGrid = new GridObject<int>(GridHelper.GenerateSquareGrid(41, 0));

            var grid = FillOutsideGrid(baseGrid, graph);
            grid = FillInsideGrid(baseGrid, graph, middleId);
            var oneCoord = grid.GetFirstLocationWhereCellEqualsValue(1);
            var twoCoord = grid.GetFirstLocationWhereCellEqualsValue(2);
            var threeCoord = grid.GetFirstLocationWhereCellEqualsValue(3);
            var specialCoord = grid.GetFirstLocationWhereCellEqualsValue(2026);
            return 0;
        }

        private GridObject<int> FillInsideGrid(
            GridObject<int> grid,
            Dictionary<int, List<int>> graph,
            int middleId)
        {
            var top = 1;
            var bottom = grid.Height - 2;
            var left = 1;
            var right = grid.Width - 2;
            var currentX = 0;
            var currentY = 0;

            while (top < bottom)
            {
                currentX++;
                currentY++;
                // go left to right along the top
                for (var i = left; i < right; i++)
                {
                    var leftNeighbour = grid.Get(currentX - 1, currentY);
                    var upNeighbour = grid.Get(currentX, currentY - 1);
                    var currentId = graph[leftNeighbour].Intersect(graph[upNeighbour]).Where(x => !_placedInGrid.Contains(x)).ToList().Single();
                    grid.Set(currentX, currentY, currentId);
                    _placedInGrid.AddWithException(currentId);
                    currentX++;
                }
                // go top down along the right
                for (var i = top; i < bottom; i++)
                {
                    var upNeighbour = grid.Get(currentX, currentY - 1);
                    var rightNeighbour = grid.Get(currentX + 1, currentY);
                    var currentId = graph[rightNeighbour].Intersect(graph[upNeighbour]).Where(x => !_placedInGrid.Contains(x)).ToList().Single();
                    grid.Set(currentX, currentY, currentId);
                    _placedInGrid.AddWithException(currentId);
                    currentY++;
                }
                // go right to left along the bottom
                for (var i = right; i > left; i--)
                {
                    var downNeighbour = grid.Get(currentX, currentY + 1);
                    var rightNeighbour = grid.Get(currentX + 1, currentY);
                    var currentId = graph[rightNeighbour].Intersect(graph[downNeighbour]).Where(x => !_placedInGrid.Contains(x)).ToList().Single();
                    grid.Set(currentX, currentY, currentId);
                    _placedInGrid.AddWithException(currentId);
                    currentX--;
                }
                // go bottom up along the left
                for (var i = bottom; i > top; i--)
                {
                    var downNeighbour = grid.Get(currentX, currentY + 1);
                    var leftNeighbour = grid.Get(currentX - 1, currentY);
                    var currentId = graph[leftNeighbour].Intersect(graph[downNeighbour]).Where(x => !_placedInGrid.Contains(x)).ToList().Single();
                    grid.Set(currentX, currentY, currentId);
                    _placedInGrid.AddWithException(currentId);
                    currentY--;
                }
                top++;
                bottom--;
                left++;
                right--;
            }
            grid.Set(left, top, middleId);
            return grid;
        }

        private GridObject<int> FillOutsideGrid(
            GridObject<int> grid,
            Dictionary<int, List<int>> graph)
        {
            // make life easier for DFS
            var cornerKeys = graph.Where(x => x.Value.Count == 2).Select(x => x.Key).ToList();
            var sideKeys = graph.Where(x => x.Value.Count == 3).Select(x => x.Key).ToList();
            _outsideGraph = graph.Where(x => x.Value.Count < 4).ToDictionary();

            Func<int, List<int>> NeighboursFunc = (current) =>
            {
                if (_outsideGraph.ContainsKey(current))
                {
                    return _outsideGraph[current];
                }
                return new List<int>();
            };

            // top right and bottom left corners
            var besideCorners = new List<(int, List<int>)>();
            // bottom right corner
            int kittyCornerId = 0;

            // will be filled with path from besideCorners to kittyCorner
            var kittyCorners = new List<(int, List<int>)>();
            int topLeft = cornerKeys[0];

            for (var i = 1; i < 4; i++)
            {
                Func<int, bool> GoalFunc = (current) =>
                {
                    return current.Equals(cornerKeys[i]);
                };
                _goalAchieved = false;
                _goalPath = new List<int>();
                _visited = new HashSet<int>();

                DFS_Weightless(
                new List<int>() { cornerKeys[0] },
                NeighboursFunc,
                GoalFunc);

                if (_goalAchieved)
                {
                    besideCorners.Add((cornerKeys[i], _goalPath));
                }
                else
                {
                    kittyCornerId = cornerKeys[i];
                }
            }

            var graphSize = besideCorners.Min(x => x.Item2.Count);
            var removeIndex = 0;

            for (var i = 0; i < 3; i++)
            {
                if (besideCorners[i].Item2.Count != graphSize)
                {
                    kittyCornerId = besideCorners[i].Item1;
                    removeIndex = i;
                }
            }
            besideCorners.RemoveAt(removeIndex);

            for (var i = 0; i < 2; i++)
            {
                Func<int, bool> GoalFunc = (current) =>
                {
                    return current.Equals(kittyCornerId);
                };
                _goalAchieved = false;
                _goalPath = new List<int>();
                _visited = new HashSet<int>();

                DFS_Weightless(
                new List<int>() { besideCorners[i].Item1 },
                NeighboursFunc,
                GoalFunc);

                if (_goalAchieved)
                {
                    kittyCorners.Add((besideCorners[i].Item1, _goalPath));
                }
                else
                {
                    throw new Exception();
                }
            }

            // besideCorners[0] is top left to top right
            // besideCorners[1] is top left to bottom left
            // kittyCorners[0] is top right to bottom right
            // kittyCorners[1] is bottom left to bottom right

            // fill in top left to top right
            for (var i = 0; i < graphSize; i++)
            {
                grid.Set(i, 0, besideCorners[0].Item2[i]);
                _placedInGrid.Add(besideCorners[0].Item2[i]);
            }
            // fill in top left to bottom left
            for (var i = 0; i < graphSize; i++)
            {
                grid.Set(0, i, besideCorners[1].Item2[i]);
                _placedInGrid.Add(besideCorners[1].Item2[i]);
            }

            // fill in top right to bottom right
            for (var i = 0; i < graphSize; i++)
            {
                grid.Set(graphSize - 1, i, kittyCorners[0].Item2[i]);
                _placedInGrid.Add(kittyCorners[0].Item2[i]);
            }
            // fill in bottom left to bottom right
            for (var i = 0; i < graphSize; i++)
            {
                grid.Set(i, graphSize - 1, kittyCorners[1].Item2[i]);
                _placedInGrid.Add(kittyCorners[1].Item2[i]);
            }


            return grid;
        }

        private void DFS_Weightless(
            List<int> current,
            Func<int, List<int>> GetNeighboursFunc,
            Func<int, bool> GoalEvaluation = null
            )
        {
            var currentNode = current.Last();
            var currentPath = current;

            if (_goalAchieved && currentPath.Count >= _goalPath.Count)
            {
                return;
            }

            if ((GoalEvaluation != null && GoalEvaluation(currentNode)))
            {
                _goalAchieved = true;
                _goalPath = currentPath;
                return;
            }

            // only process each node once
            if (!_visited.Add(currentNode))
            {
                return;
            }

            // Neighbours are figured out before objects are passed in, so no logic around that here.
            foreach (var neighbour in GetNeighboursFunc(currentNode).Where(x => !_visited.Contains(x)))
            {
                var newPath = currentPath.Clone();
                newPath.Add(neighbour);
                DFS_Weightless(newPath, GetNeighboursFunc, GoalEvaluation);
            }
        }
    }
}