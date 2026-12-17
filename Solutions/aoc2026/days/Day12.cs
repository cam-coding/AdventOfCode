using AdventLibrary;
using AdventLibrary.Extensions;
using AdventLibrary.Helpers.Grids;
using AdventLibrary.PathFinding;

namespace aoc2026
{
    public class Day12 : ISolver
    {
        private string _filePath;
        private char[] _delimiterChars = { ' ', ',', '.', ':', '-', '>', '<', '+', '=', '\t' };
        Dictionary<string, Dictionary<GridLocation<int>, Dictionary<GridLocation<int>, long>>> _gridCostDict =
            new Dictionary<string, Dictionary<GridLocation<int>, Dictionary<GridLocation<int>, long>>>();
        List<GridLocation<int>> _keyPoints;
        Dictionary<GridLocation<int>, GridLocation<int>> _entranceToDirection;
        Dictionary<GridLocation<int>, GridLocation<int>> _exitToDirection;
        Dictionary<string, GridObject<char>> _recursionGrids;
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
            _recursionGrids = new Dictionary<string, GridObject<char>>();
            var basicGrids = new Dictionary<string, GridObject<char>>();
            var groups = input.LineGroupsSeperatedByWhiteSpace;

            for (var i = 0; i < groups.Count; i += 3)
            {
                var keyGroups = groups[i];
                var key = keyGroups.First().Split('"')[1];

                var recursionGrid = new GridObject<char>(GridHelper.GenerateGridFromStrings(groups[i + 1]));
                _recursionGrids.Add(key, recursionGrid);
                var basicGrid = new GridObject<char>(GridHelper.GenerateGridFromStrings(groups[i + 2]));
                basicGrids.Add(key, basicGrid);
            }

            int size = basicGrids.First().Value.Width - 1;
            int midpoint = size / 2;
            _keyPoints = new List<GridLocation<int>>()
            {
                new GridLocation<int>(midpoint, 0), // top
                new GridLocation<int>(size, midpoint), // right
                new GridLocation<int>(midpoint, size), // bottom
                new GridLocation<int>(0, midpoint), // left
            };

            _entranceToDirection = new Dictionary<GridLocation<int>, GridLocation<int>>()
            {
                { _keyPoints[0], Directions.Down }, //if you're coming from the top you are going down
                { _keyPoints[1], Directions.Left }, // if you are coming from the right you are going left
                { _keyPoints[2], Directions.Up },
                { _keyPoints[3], Directions.Right },
            };

            _exitToDirection = new Dictionary<GridLocation<int>, GridLocation<int>>()
            {
                { _keyPoints[0], Directions.Up }, // top you leave going up
                { _keyPoints[1], Directions.Right }, // right you leave going right
                { _keyPoints[2], Directions.Down },
                { _keyPoints[3], Directions.Left },
            };

            foreach (var pair in basicGrids)
            {
                var key = pair.Key;
                var grid = pair.Value;
                var unorderedEdges = grid.GetAllLocationWhereCellEqualsValue('.');

                //  if you enter this grid going the key direction, you can lookup your output
                // direction/edge and find how much it costs to get there
                var costDict = GenerateEmptyDictionary();

                for (var i = 0; i < _keyPoints.Count; i++)
                {
                    var paths = Dijkstra(grid, _keyPoints[i]);
                    for (var j = i + 1; j < _keyPoints.Count; j++)
                    {
                        if (paths.ContainsKey(_keyPoints[j]))
                        {
                            var startTranslated = _entranceToDirection[_keyPoints[i]];
                            var endTranslated = _exitToDirection[_keyPoints[j]];
                            costDict[startTranslated][endTranslated] = paths[_keyPoints[j]].Distance + 1;
                            costDict[Directions.Opposites[endTranslated]][Directions.Opposites[startTranslated]] = paths[_keyPoints[j]].Distance + 1;
                        }
                    }
                }
                _gridCostDict.Add(key, costDict);
            }

            /*
            var blurg = new List<(string key, int distance, GridLocation<int> start, GridLocation<int> end)>();
            foreach (var key in _gridCostDict.Keys)
            {
                var grid = _recursionGrids[key];

                for (var i = 0; i < grid.Height; i++)
                {
                    var dijk = DijkstraWithDirection(grid, new GridLocation<int>(0, i), Directions.Right, _gridCostDict);
                    if (dijk.Any(x => x.Key.location.X == grid.Width - 1))
                    {
                        var paths = dijk.Where(x => x.Key.location.X == grid.Width - 1).ToList();
                        var min = paths.Min(x => x.Value.Distance);
                        var bestPath = paths.First(x => x.Value.Distance == min);
                        var pathLength = PathLength(bestPath.Value.Path, new GridLocation<int>(0, i), Directions.Right, grid);
                        blurg.Add((key, pathLength, new GridLocation<int>(0, i), bestPath.Value.Path.Last().location));
                    }
                }
            }*/

            return Recursion(_gridCostDict, 1);
        }

        private Dictionary<GridLocation<int>, Dictionary<GridLocation<int>, long>> GenerateEmptyDictionary()
        {
            var costDict = new Dictionary<GridLocation<int>, Dictionary<GridLocation<int>, long>>();

            foreach (var dir1 in Directions.OrthogonalDirections)
            {
                var dict = new Dictionary<GridLocation<int>, long>();
                foreach (var dir2 in Directions.OrthogonalDirections)
                {
                    if (dir1 == Directions.Opposites[dir2])
                        continue;
                    dict.Add(dir2, -1);
                }
                costDict.Add(dir1, dict);
            }

            return costDict;
        }

        private long Recursion(Dictionary<string, Dictionary<GridLocation<int>, Dictionary<GridLocation<int>, long>>> costDict, int layer)
        {
            if (layer == 10)
            {
                return costDict["T"][new GridLocation<int>(1, 0)][new GridLocation<int>(1, 0)] - 1;
            }
            var newCostDict = new Dictionary<string, Dictionary<GridLocation<int>, Dictionary<GridLocation<int>, long>>>();
            foreach (var key in costDict.Keys)
            {
                var innerDict = GenerateEmptyDictionary();
                var grid = _recursionGrids[key];

                foreach (var startingPoint in _keyPoints)
                {
                    // okay I think dijkstra needs to be rejigged with a specific goal location and direction.
                    // currently it's being cheeky and thinking exiting out the right of the middle bottom node counts
                    var dijk = DijkstraWithDirection(grid, startingPoint, _entranceToDirection[startingPoint], costDict);
                    foreach (var endingPoint in _keyPoints)
                    {
                        var goalDirection = _exitToDirection[endingPoint];
                        if (startingPoint == endingPoint)
                        {
                            continue;
                        }
                        if (dijk.Any(x => x.Key.location == endingPoint))
                        {
                            var valid = dijk.Where(x => x.Key.location == endingPoint &&
                                _gridCostDict[grid.Get(endingPoint).ToString()][x.Key.direction][goalDirection] != -1).ToList();
                            if (valid.IsEmpty())
                            {
                                continue;
                            }
                            var pathLength = PathLength(costDict, valid[0].Value.Path, startingPoint, _entranceToDirection[startingPoint], goalDirection, grid);

                            var startTranslated = _entranceToDirection[startingPoint];
                            var endTranslated = _exitToDirection[endingPoint];
                            innerDict[startTranslated][endTranslated] = pathLength;
                            innerDict[Directions.Opposites[endTranslated]][Directions.Opposites[startTranslated]] = pathLength;
                        }
                    }
                }

                newCostDict.Add(key, innerDict);
            }
            // var myAnswer = newCostDict["T"][new GridLocation<int>(1, 0)][new GridLocation<int>(1, 0)] - 1;
            return Recursion(newCostDict, layer + 1);
        }

        private long PathLength(
        Dictionary<string, Dictionary<GridLocation<int>, Dictionary<GridLocation<int>, long>>> costDict,
        List<(GridLocation<int> location, GridLocation<int> direction)> Path,
        GridLocation<int> currentLocation,
        GridLocation<int> currentDirection,
        GridLocation<int> goalDirection,
        GridObject<char> grid)
        {
            long count = 0;
            for (var i = 0; i < Path.Count; i++)
            {
                var val = costDict[grid.Get(currentLocation).ToString()][currentDirection][Path[i].direction];
                if (val == -1)
                    throw new Exception(); // this shouldn't happen and indicates and error
                // ex get the cost within grid "T". Starting on the left side going right and outputting right
                count += val;

                currentLocation = Path[i].location;
                currentDirection = Path[i].direction;
            }
            var val2 = costDict[grid.Get(currentLocation).ToString()][currentDirection][goalDirection];
            if (val2 == -1)
                throw new Exception(); // this shouldn't happen and indicates and error
            count += val2;

            return count;
        }

        private object Part2(bool isTest = false)
        {
            return 0;
        }

        public static Dictionary<GridLocation<int>, (long Distance, List<GridLocation<int>> Path)> Dijkstra(
        GridObject<char> grid, GridLocation<int> startLocation)
        {
            Func<GridLocation<int>, List<GridLocation<int>>> NeighboursFunc = (node) =>
            {
                var neighbours = new List<GridLocation<int>>();
                foreach (var edge in grid.GetOrthogonalNeighbours(node))
                {
                    // remove any edges where the height difference is too great
                    if (grid.Get(edge) == '.')
                    {
                        neighbours.Add(edge);
                    }
                }
                return neighbours;
            };
            Func<GridLocation<int>, GridLocation<int>, long> WeightFunc = (current, neigh) =>
            {
                return 1;
            };

            Func<GridLocation<int>, bool> GoalFunc = (current) =>
            {
                return false;
            };
            return Dijkstra<GridLocation<int>>.SearchEverywhereLongs(startLocation, NeighboursFunc, WeightFunc, GoalFunc);
        }

        public Dictionary<(GridLocation<int> location, GridLocation<int> direction), (long Distance, List<(GridLocation<int> location, GridLocation<int> direction)> Path)> DijkstraWithDirection(
        GridObject<char> grid,
        GridLocation<int> startLocation,
        GridLocation<int> startDirection,
        Dictionary<string, Dictionary<GridLocation<int>, Dictionary<GridLocation<int>, long>>> costDict)
        {
            Func<(GridLocation<int> location, GridLocation<int> direction), List<(GridLocation<int> location, GridLocation<int> direction)>> NeighboursFunc = (node) =>
            {
                var neighbours = new List<(GridLocation<int> location, GridLocation<int> direction)>();
                foreach (var edge in grid.GetOrthogonalNeighbours(node.location))
                {
                    // what direction do we face to enter the edge?
                    var newDirection = edge - node.location;
                    // don't go back the way we came
                    if (node.direction == Directions.Opposites[newDirection])
                    {
                        continue;
                    }

                    var currentValue = grid.Get(node.location);
                    var edgeValue = grid.Get(edge);

                    var keyCostDict = costDict[currentValue.ToString()][node.direction];

                    // does our grid actually let us go from the current direction to the new direction?
                    // aka if we enter from the left side and want to leave on the right side, is that possible?
                    if (keyCostDict[newDirection] != -1)
                    {
                        neighbours.Add((edge, newDirection));
                    }
                }
                return neighbours;
            };
            Func<(GridLocation<int> location, GridLocation<int> direction), (GridLocation<int> location, GridLocation<int> direction), long> WeightFunc = (current, neigh) =>
            {
                var currentValue = grid.Get(current.location);
                var edgeValue = grid.Get(neigh.location);

                // what direction do we face to enter the edge?
                var newDirection = neigh.location - current.location;
                var keyCostDict = costDict[currentValue.ToString()][current.direction];
                if (keyCostDict[newDirection] != -1)
                {
                    return keyCostDict[newDirection];
                }
                else
                {
                    throw new Exception();
                }
            };

            Func<(GridLocation<int> location, GridLocation<int> direction), bool> GoalFunc = (current) =>
            {
                return false;
            };
            return Dijkstra<(GridLocation<int> location, GridLocation<int> direction)>.SearchEverywhereLongs((startLocation, startDirection), NeighboursFunc, WeightFunc, GoalFunc);
        }
    }
}