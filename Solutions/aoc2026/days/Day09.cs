using AdventLibrary;
using AdventLibrary.Helpers.Grids;

namespace aoc2026
{
    public class Day09 : ISolver
    {
        private string _filePath;
        private char[] _delimiterChars = { ' ', ',', '.', ':', '-', '>', '<', '+', '=', '\t' };
        private char[] _symbols = { '|', '-', 'F', '7', 'L', 'J' };

        private GridObject<char> _grid;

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
            //grid.Print();
            _grid = grid;
            return CalcuteCost(grid);
        }

        private object Part2(bool isTest = false)
        {
            //grid is partially filled from p1
            var location = new GridLocation<int>(0, 0);
            var currentValue = _grid.Get(location);
            var direction = Directions.Right;

            var spacesEmpty = _grid.GetAllLocationWhereCellEqualsValue('.').Count();

            var answer = Recursion(spacesEmpty, location, direction);
            // _grid.Print();
            return CalcuteCost(_grid);
        }

        private bool Recursion(int spacesEmpty, GridLocation<int> loc, GridLocation<int> dir)
        {
            if (spacesEmpty == 0)
            {
                return true;
            }

            GridLocation<int> currentLoc;
            GridLocation<int> currentDir;
            // trace through path until we come to a new empty location and have a new dir
            if (FindEndOfPath(loc, dir, out currentLoc, out currentDir))
            {
                // find what symbols we could put into the spot we are standing on
                var validSymbols = _symbols.Where(x => CanAccept(x, currentDir)).ToList();
                var requiredExits = GetRequiredEndsToFill(currentLoc, currentDir);
                if (requiredExits.Count() > 1)
                {
                    return false;
                }
                else if (requiredExits.Count == 1)
                {
                    var requiredSymbol = GetCharacterThatFits(currentDir, requiredExits.Single());
                    validSymbols.RemoveAll(x => x != requiredSymbol);
                }
                foreach (var valid in validSymbols)
                {
                    //get what direction that symbol would turn us
                    var newDir = GetExitDirection(valid, currentDir);

                    // get the next location and value
                    var tempLoc = currentLoc + newDir;
                    if (_grid.WithinGrid(tempLoc))
                    {
                        var tempValue = _grid.Get(tempLoc);

                        // can we enter the next location from this direction? Or run into a wall?
                        if (CanAccept(tempValue, newDir))
                        {
                            _grid.Set(currentLoc, valid);
                            if (Recursion(spacesEmpty - 1, currentLoc, newDir))
                            {
                                return true;
                            }
                        }
                    }
                }

                //if we get here it didn't work
                _grid.Set(currentLoc, '.');
            }
            return false;
        }

        private List<GridLocation<int>> GetRequiredEndsToFill(GridLocation<int> location, GridLocation<int> direction)
        {
            var directions = Directions.OrthogonalDirections.ToList();
            // don't look at the direction we just came from
            directions.Remove(Directions.Opposites[direction]);

            return directions.Where(dir =>
            {
                var nextLocation = location + dir;
                if (_grid.WithinGrid(nextLocation))
                {
                    var value = _grid.Get(nextLocation);
                    if (value != '.' && CanAccept(value, dir))
                    {
                        return true;
                    }
                }
                return false;
            }).ToList();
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

        private bool CanAccept(char value, GridLocation<int> enterDirection)
        {
            if (value == '.')
            {
                return true;
            }
            else if (value == '|')
            {
                return enterDirection == Directions.Up || enterDirection == Directions.Down;
            }
            else if (value == '-')
            {
                return enterDirection == Directions.Left || enterDirection == Directions.Right;
            }
            else if (value == 'F')
            {
                return enterDirection == Directions.Up || enterDirection == Directions.Left;
            }
            else if (value == '7')
            {
                return enterDirection == Directions.Up || enterDirection == Directions.Right;
            }
            else if (value == 'L')
            {
                return enterDirection == Directions.Down || enterDirection == Directions.Left;
            }
            else if (value == 'J')
            {
                return enterDirection == Directions.Down || enterDirection == Directions.Right;
            }
            return false;
        }

        private GridLocation<int> GetExitDirection(char value, GridLocation<int> enterDirection)
        {
            if (value == '|')
            {
                return enterDirection == Directions.Up ? Directions.Up : Directions.Down;
            }
            else if (value == '-')
            {
                return enterDirection == Directions.Left ? Directions.Left : Directions.Right;
            }
            else if (value == 'F')
            {
                return enterDirection == Directions.Up ? Directions.Right : Directions.Down;
            }
            else if (value == '7')
            {
                return enterDirection == Directions.Up ? Directions.Left : Directions.Down;
            }
            else if (value == 'L')
            {
                return enterDirection == Directions.Down ? Directions.Right : Directions.Up;
            }
            else if (value == 'J')
            {
                return enterDirection == Directions.Down ? Directions.Left : Directions.Up;
            }
            throw new Exception();
        }

        private char GetCharacterThatFits(GridLocation<int> entranceDirection, GridLocation<int> exitDirection)
        {
            if (entranceDirection == Directions.Opposites[exitDirection])
            {
                throw new Exception();
            }
            if (entranceDirection == Directions.Left)
            {
                if (exitDirection == Directions.Down)
                    return 'F';
                if (exitDirection == Directions.Left)
                    return '-';
                if (exitDirection == Directions.Up)
                    return 'L';
            }
            else if (entranceDirection == Directions.Right)
            {
                if (exitDirection == Directions.Down)
                    return '7';
                if (exitDirection == Directions.Right)
                    return '-';
                if (exitDirection == Directions.Up)
                    return 'J';
            }
            else if (entranceDirection == Directions.Up)
            {
                if (exitDirection == Directions.Up)
                    return '|';
                if (exitDirection == Directions.Right)
                    return 'F';
                if (exitDirection == Directions.Left)
                    return '7';
            }
            else if (entranceDirection == Directions.Down)
            {
                if (exitDirection == Directions.Down)
                    return '|';
                if (exitDirection == Directions.Right)
                    return 'L';
                if (exitDirection == Directions.Left)
                    return 'J';
            }
            throw new Exception();
        }

        private bool FindEndOfPath(
        GridLocation<int> currentLocation,
        GridLocation<int> currentDirection,
        out GridLocation<int> newLocation,
        out GridLocation<int> newDirection)
        {
            var history = new HashSet<GridLocation<int>>() { currentLocation };
            var current = currentLocation + currentDirection;
            var direction = currentDirection;
            char currentValue = _grid.Get(current);
            newLocation = null;
            newDirection = null;
            while (currentValue != '.')
            {
                if (history.Contains(current))
                {
                    return false;
                }
                history.Add(current);
                direction = GetExitDirection(_grid.Get(current), direction);
                current = current + direction;
                currentValue = _grid.Get(current);
                if (!CanAccept(currentValue, direction))
                {
                    return false;
                }
            }

            newLocation = current;
            newDirection = direction;
            return true;
        }
    }
}