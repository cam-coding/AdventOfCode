using AdventLibrary;
using AdventLibrary.Helpers.Grids;

namespace aoc2026
{
    public class Day09 : ISolver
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
            var emptyLocations = grid.GetAllLocationsWhere(x => grid.Get(x) == '.');

            var startCount = emptyLocations.Count;
            var endCount = 0;
            while (startCount != endCount)
            {
                startCount = emptyLocations.Count;
                var filledSpots = new List<GridLocation<int>>();

                foreach (var loc in emptyLocations)
                {
                    var emptyNeighbours = Directions.OrthogonalDirections.Where(x =>
                    {
                        char value;
                        if (grid.TryGet(out value, loc + x))
                        {
                            return value == '.';
                        }
                        return false;
                    }).ToList();
                    var emptyNeigh = emptyNeighbours.Count == 1 ? emptyNeighbours[0] : null;

                    var leftNeighbour = loc + Directions.Left;
                    var leftVal = grid.WithinGrid(leftNeighbour) ? grid.Get(leftNeighbour) : '0';
                    var leftIn = leftVal == '-' || leftVal == 'F' || leftVal == 'L';
                    var rightNeighbour = loc + Directions.Right;
                    var rightVal = grid.WithinGrid(rightNeighbour) ? grid.Get(rightNeighbour) : '0';
                    var rightIn = rightVal == '-' || rightVal == '7' || rightVal == 'J';
                    var upNeighbour = loc + Directions.Up;
                    var upVal = grid.WithinGrid(upNeighbour) ? grid.Get(upNeighbour) : '0';
                    var upIn = upVal == '|' || upVal == '7' || upVal == 'F';
                    var downNeighbour = loc + Directions.Down;
                    var downVal = grid.WithinGrid(downNeighbour) ? grid.Get(downNeighbour) : '0';
                    var downIn = downVal == '|' || downVal == 'J' || downVal == 'L';

                    if ((leftIn && upIn))
                    {
                        grid.Set(loc, 'J');
                        filledSpots.Add(loc);
                        continue;
                    }
                    else if ((leftIn && rightIn))
                    {
                        grid.Set(loc, '-');
                        filledSpots.Add(loc);
                        continue;
                    }
                    else if ((leftIn && downIn))
                    {
                        grid.Set(loc, '7');
                        filledSpots.Add(loc);
                        continue;
                    }
                    else if ((rightIn && upIn))
                    {
                        grid.Set(loc, 'L');
                        filledSpots.Add(loc);
                        continue;
                    }
                    else if ((rightIn && downIn))
                    {
                        grid.Set(loc, 'F');
                        filledSpots.Add(loc);
                        continue;
                    }
                    else if ((downIn && upIn))
                    {
                        grid.Set(loc, '|');
                        filledSpots.Add(loc);
                        continue;
                    }

                    if ((leftIn && emptyNeigh != null && emptyNeigh == Directions.Up) ||
                        (upIn && emptyNeigh != null && emptyNeigh == Directions.Left))
                    {
                        grid.Set(loc, 'J');
                        filledSpots.Add(loc);
                        continue;
                    }
                    else if ((leftIn && emptyNeigh != null && emptyNeigh == Directions.Right) ||
                        (rightIn && emptyNeigh != null && emptyNeigh == Directions.Left))
                    {
                        grid.Set(loc, '-');
                        filledSpots.Add(loc);
                        continue;
                    }
                    else if ((leftIn && emptyNeigh != null && emptyNeigh == Directions.Down) ||
                        (downIn && emptyNeigh != null && emptyNeigh == Directions.Left))
                    {
                        grid.Set(loc, '7');
                        filledSpots.Add(loc);
                        continue;
                    }
                    else if ((rightIn && emptyNeigh != null && emptyNeigh == Directions.Up) ||
                        (upIn && emptyNeigh != null && emptyNeigh == Directions.Right))
                    {
                        grid.Set(loc, 'L');
                        filledSpots.Add(loc);
                        continue;
                    }
                    else if ((rightIn && emptyNeigh != null && emptyNeigh == Directions.Down) ||
                        (downIn && emptyNeigh != null && emptyNeigh == Directions.Right))
                    {
                        grid.Set(loc, 'F');
                        filledSpots.Add(loc);
                        continue;
                    }
                    else if ((downIn && emptyNeigh != null && emptyNeigh == Directions.Up) ||
                        (upIn && emptyNeigh != null && emptyNeigh == Directions.Down))
                    {
                        grid.Set(loc, '|');
                        filledSpots.Add(loc);
                        continue;
                    }
                    // if there are exactly 2 empty neighbours and
                    // nothing coming in
                    if (emptyNeighbours.Count() == 2 &&
                        !rightIn &&
                        !leftIn &&
                        !upIn &&
                        !downIn)
                    {
                        grid.Set(loc, GetInsertDirectionValue(emptyNeighbours));
                        filledSpots.Add(loc);
                    }
                }

                foreach (var loc in filledSpots)
                {
                    emptyLocations.Remove(loc);
                }

                endCount = emptyLocations.Count;
            }
            // grid.Print();
            return CalcuteCost(grid);
        }

        private object Part2(bool isTest = false)
        {
            return 0;
        }

        private long CalcuteCost(GridObject<char> grid)
        {
            long cost = 0;
            var costDict = new Dictionary<char, long>()
            {
                { '|', 2 },
                { '-', 3 },
                { 'F', 5 },
                { '7', 7 },
                { 'L', 11 },
                { 'J', 13 },
            };
            foreach (var loc in grid.GetAllLocations())
            {
                var value = grid.Get(loc);
                if (value == '.' || value == '#')
                {
                    continue;
                }
                cost += costDict[value] * (1 + loc.Y * 1 + loc.X * 1000);
            }
            return cost;
        }

        private char GetInsertDirectionValue(List<GridLocation<int>> directions)
        {
            if (directions.Contains(Directions.Up) && directions.Contains(Directions.Right))
            {
                return 'L';
            }
            else if (directions.Contains(Directions.Up) && directions.Contains(Directions.Left))
            {
                return 'J';
            }
            else if (directions.Contains(Directions.Down) && directions.Contains(Directions.Right))
            {
                return 'F';
            }
            else if (directions.Contains(Directions.Down) && directions.Contains(Directions.Left))
            {
                return '7';
            }
            else if (directions.Contains(Directions.Up) && directions.Contains(Directions.Down))
            {
                return '|';
            }
            else if (directions.Contains(Directions.Left) && directions.Contains(Directions.Right))
            {
                return '-';
            }
            throw new Exception();
        }
    }
}