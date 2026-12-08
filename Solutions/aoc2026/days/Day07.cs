using AdventLibrary;
using AdventLibrary.Helpers.Grids;

namespace aoc2026
{
    public class Day07 : ISolver
    {
        private string _filePath;
        private char[] _delimiterChars = { ' ', ',', '.', ':', '-', '>', '<', '+', '=', '\t' };
        private Dictionary<string, List<string>> _dict = new Dictionary<string, List<string>>();
        private Dictionary<string, List<string>> _inverseDict = new Dictionary<string, List<string>>();
        private Dictionary<string, GridLocation<int>> _memo = new Dictionary<string, GridLocation<int>>();
        private HashSet<string> _goesNowhere;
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

            foreach (var line in lines)
            {
                var token = line.Split(' ').First();
                if (_dict.ContainsKey(token))
                {
                    _dict[token].Add(line);
                }
                else
                {
                    _dict.Add(token, new List<string>() { line });
                }
            }

            return FindCoords("SHOVEL").ToString();
        }

        private object Part2(bool isTest = false)
        {
            if (isTest)
            {
                return 0;
            }
            _memo = new Dictionary<string, GridLocation<int>>();
            _dict = new Dictionary<string, List<string>>();
            _inverseDict = new Dictionary<string, List<string>>();
            var input = new InputObjectCollection(_filePath);
            var lines = input.Lines;
            var workingLines = new List<string>();

            foreach (var line in lines)
            {
                var tokens = line.Split(' ');
                var token = tokens.First();
                var lastToken = tokens.Last();

                if (line.Contains("is at"))
                {
                    var coords = line.GetCoordsFromString();
                    _memo.Add(token, coords);
                }
                else
                {
                    workingLines.Add(line);

                    /*
                    if (_dict.ContainsKey(token))
                    {
                        _dict[token].Add(line);
                    }
                    else
                    {
                        _dict.Add(token, new List<string>() { line });
                    }

                    if (!line.Contains("is at"))
                    {

                        if (_inverseDict.ContainsKey(lastToken))
                        {
                            _inverseDict[lastToken].Add(line);
                        }
                        else
                        {
                            _inverseDict.Add(lastToken, new List<string>() { line });
                        }
                    }

                    if (line.Contains("between"))
                    {
                        var otherToken = tokens[3];
                        if (_inverseDict.ContainsKey(otherToken))
                        {
                            _inverseDict[otherToken].Add(line);
                        }
                        else
                        {
                            _inverseDict.Add(otherToken, new List<string>() { line });
                        }
                    }*/
                }
            }

            var hasChanged = true;

            while (hasChanged)
            {
                hasChanged = false;
                for (var i = 0; i < workingLines.Count; i++)
                {
                    var token = workingLines[i].Split(' ').First();
                    if (workingLines[i].Contains("from"))
                    {
                        var referencePointName = workingLines[i].Split(' ').Last();
                        if (_memo.ContainsKey(referencePointName))
                        {
                            var coordsAdjustment = StringParsing.GetCoordsFromString(workingLines[i]);
                            var pointCoords = _memo[referencePointName];
                            _memo.Add(token, pointCoords + coordsAdjustment);
                            hasChanged = true;
                            workingLines.RemoveAt(i);
                            i--;
                        }
                    }
                    else if (workingLines[i].Contains("between"))
                    {
                        var tokens = workingLines[i].Split(' ');
                        var pointOneName = tokens[3];
                        var pointTwoName = tokens[5];
                        if (_memo.ContainsKey(pointOneName) && _memo.ContainsKey(pointTwoName))
                        {
                            var pointOneCoords = _memo[pointOneName];
                            var pointTwoCoords = _memo[pointTwoName];
                            _memo.Add(token, GridLocationHelper.GetPointBetween(pointOneCoords, pointTwoCoords));
                            hasChanged = true;
                            workingLines.RemoveAt(i);
                            i--;
                        }
                    }
                }
            }

            foreach (var line in workingLines)
            {
                var token = line.Split(' ').First();
                if (_dict.ContainsKey(token))
                {
                    _dict[token].Add(line);
                }
                else
                {
                    _dict.Add(token, new List<string>() { line });
                }
            }

            _goesNowhere = new HashSet<string>();
            var goesNowhereStart = 0;
            var goesNowhereEnd = 1;
            var startingValue = _memo.Count * _dict.Count;
            var finalValue = 0;

            while (goesNowhereStart != goesNowhereEnd)
            {
                goesNowhereStart = _goesNowhere.Count;
                _goesNowhere = new HashSet<string>();
                while (startingValue != finalValue)
                {
                    startingValue = _memo.Count * _dict.Count;
                    for (var i = 0; i < workingLines.Count; i++)
                    {
                        var token = workingLines[i].Split(' ').First();
                        var coords = FindCoords3(token);
                        if (coords != null && !_memo.ContainsKey(token))
                        {
                            _memo.Add(token, coords);
                            workingLines.RemoveAt(i);
                            i--;
                        }
                    }
                    finalValue = _memo.Count * _dict.Count;
                }
                goesNowhereEnd = _goesNowhere.Count;
            }

            // it's a hashset but it will only ever have 1 item
            var fromList = new Dictionary<string, HashSet<string>>();
            var betweenList = new Dictionary<string, HashSet<string>>();
            foreach (var line in lines)
            {
                var tokens = line.Split(' ');
                var token = tokens[0];
                if (line.Contains("between"))
                {
                    betweenList = TryAdd(betweenList, token, tokens[3]);
                    betweenList = TryAdd(betweenList, token, tokens[5]);
                    betweenList = TryAdd(betweenList, tokens[3], token);
                    betweenList = TryAdd(betweenList, tokens[3], tokens[5]);
                    betweenList = TryAdd(betweenList, tokens[5], token);
                    betweenList = TryAdd(betweenList, tokens[5], tokens[3]);
                }
                else if (line.Contains("from"))
                {
                    var lastToken = tokens.Last();
                    fromList = TryAdd(fromList, token, lastToken);
                    fromList = TryAdd(fromList, lastToken, token);
                }
            }

            var startCount = fromList.Count * betweenList.Count;
            var endCount = 0;

            while (startCount != endCount)
            {
                startCount = fromList.Count * betweenList.Count;

                var fromRemoval = new HashSet<string>();
                foreach (var key in fromList.Keys)
                {
                    if (_memo.ContainsKey(key))
                    {
                        fromRemoval.Add(key);
                        continue;
                    }
                    var otherPoint = fromList[key].First();
                    if (_memo.ContainsKey(otherPoint))
                    {
                        string line = string.Empty;
                        if (_dict.ContainsKey(key) && _dict[key].Any(x => x.Contains("from") && x.Contains(otherPoint)))
                        {
                            line = _dict[key].Single(x => x.Contains("from") && x.Contains(otherPoint));
                            var adjustment = line.GetCoordsFromString();
                            _memo.Add(key, _memo[otherPoint] + adjustment);
                            fromRemoval.Add(key);
                        }
                        else if (_dict.ContainsKey(otherPoint) && _dict[otherPoint].Any(x => x.Contains("from") && x.Contains(key)))
                        {
                            line = _dict[otherPoint].Single(x => x.Contains("from") && x.Contains(key));
                            var adjustment = line.GetCoordsFromString();
                            _memo.Add(key, _memo[otherPoint] - adjustment);
                            fromRemoval.Add(key);
                        }
                    }
                }

                foreach (var item in fromRemoval)
                {
                    fromList.Remove(item);
                }

                var betweenRemoval = new HashSet<string>();
                foreach (var key in betweenList.Keys)
                {
                    if (_memo.ContainsKey(key))
                    {
                        betweenRemoval.Add(key);
                        continue;
                    }
                    var point1 = betweenList[key].First();
                    var point2 = betweenList[key].Last();
                    if (_memo.ContainsKey(point1) && _memo.ContainsKey(point2))
                    {
                        string line = string.Empty;
                        if (_dict.ContainsKey(key) && _dict[key].Any(x => x.Contains("between") && x.Contains(point1) && x.Contains(point2)))
                        {
                            line = _dict[key].First(x => x.Contains("between") && x.Contains(point1) && x.Contains(point2));
                        }
                        else if (_dict.ContainsKey(point1) && _dict[point1].Any(x => x.Contains("between") && x.Contains(key) && x.Contains(point2)))
                        {
                            line = _dict[point1].Single(x => x.Contains("between") && x.Contains(key) && x.Contains(point2));
                        }
                        else if (_dict.ContainsKey(point2) && _dict[point2].Any(x => x.Contains("between") && x.Contains(key) && x.Contains(point1)))
                        {
                            line = _dict[point2].Single(x => x.Contains("between") && x.Contains(key) && x.Contains(point1));
                        }
                        if (!line.Equals(string.Empty))
                        {
                            var tokens = line.Split(' ');
                            var point1coords = _memo[point1];
                            var point2coords = _memo[point2];
                            // we are between, easy
                            if (tokens[0].Equals(key))
                            {
                                _memo.Add(key, GridLocationHelper.GetPointBetween(point1coords, point2coords));
                                betweenRemoval.Add(key);
                            }
                            else if (tokens[0].Equals(point1))
                            {
                                var delta = point2coords - point1coords;
                                _memo.Add(key, point1coords - delta);
                                betweenRemoval.Add(key);
                            }
                            else if (tokens[0].Equals(point2))
                            {
                                var delta = point1coords - point2coords;
                                _memo.Add(key, point2coords - delta);
                                betweenRemoval.Add(key);
                            }
                            else
                            {
                                throw new Exception();
                            }
                        }
                    }
                }

                foreach (var item in betweenRemoval)
                {
                    betweenList.Remove(item);
                }

                endCount = fromList.Count * betweenList.Count;
            }

            return FindCoords3("X").ToString();
        }

        private void BuildGraph(List<string> lines)
        {
            var adjListBuilding = new Dictionary<string, HashSet<string>>();
            foreach (var line in lines)
            {
                var tokens = line.Split(' ');
                var token = tokens[0];
                if (line.Contains("is at"))
                {
                    continue;
                }
                else if (line.Contains("between"))
                {
                    adjListBuilding = TryAdd(adjListBuilding, token, tokens[3]);
                    adjListBuilding = TryAdd(adjListBuilding, token, tokens[5]);
                    adjListBuilding = TryAdd(adjListBuilding, tokens[3], token);
                    adjListBuilding = TryAdd(adjListBuilding, tokens[3], tokens[5]);
                    adjListBuilding = TryAdd(adjListBuilding, tokens[5], token);
                    adjListBuilding = TryAdd(adjListBuilding, tokens[5], tokens[3]);
                }
                else if (line.Contains("from"))
                {
                    var lastToken = tokens.Last();
                    adjListBuilding = TryAdd(adjListBuilding, token, lastToken);
                    adjListBuilding = TryAdd(adjListBuilding, lastToken, token);
                }
            }
            var adjListDone = adjListBuilding.ToDictionary(y => y.Key, y => y.Value.ToList());
            GraphVisualizerWrapper.StartVisualizerProgram(adjListDone);
        }

        private Dictionary<string, HashSet<string>> TryAdd(Dictionary<string, HashSet<string>> dict, string key, string value)
        {
            if (dict.ContainsKey(key))
            {
                dict[key].Add(value);
            }
            else
            {
                dict.Add(key, new HashSet<string>() { value });
            }
            return dict;
        }

        private GridLocation<int> FindCoords(string goal)
        {
            if (_memo.ContainsKey(goal))
            {
                return _memo[goal];
            }
            var lines = _dict[goal];
            if (lines.Any(x => x.Contains("is at")))
            {
                var line = lines.First(x => x.Contains("is at"));
                var coords = StringParsing.GetCoordsFromString(line);
                _memo.Add(goal, coords);
                return coords;
            }

            foreach (var line in lines)
            {
                if (line.Contains("from"))
                {
                    var coordsAdjustment = StringParsing.GetCoordsFromString(line);
                    var pointName = line.Split(' ').Last();
                    var pointCoords = _memo.ContainsKey(pointName) ? _memo[pointName] : FindCoords(pointName);
                    return pointCoords + coordsAdjustment;
                }
                else if (line.Contains("between"))
                {
                    var tokens = line.Split(' ');
                    var pointOneName = tokens[3];
                    var pointTwoName = tokens[5];
                    var pointOneCoords = _memo.ContainsKey(pointOneName) ? _memo[pointOneName] : FindCoords(pointOneName);
                    var pointTwoCoords = _memo.ContainsKey(pointTwoName) ? _memo[pointTwoName] : FindCoords(pointTwoName);
                    return GridLocationHelper.GetPointBetween(pointOneCoords, pointTwoCoords);
                }
                else
                {
                    throw new Exception();
                }
            }

            throw new Exception();
        }

        private GridLocation<int> FindCoords3(string goal)
        {
            if (_goesNowhere.Contains(goal) || !_dict.ContainsKey(goal))
            {
                return null;
            }
            var lines = _dict[goal];

            if (_memo.ContainsKey(goal))
            {
                var goalCoords = _memo[goal];
                var solvedLines = new List<string>();
                foreach (var line in lines)
                {
                    if (line.Contains("from"))
                    {
                        var coordsAdjustment = StringParsing.GetCoordsFromString(line);
                        var pointName = line.Split(' ').Last();
                        var pointCoords = goalCoords - coordsAdjustment;
                        _memo.TryAdd(pointName, pointCoords);
                        solvedLines.Add(line);
                    }
                    else if (line.Contains("between"))
                    {
                        var tokens = line.Split(' ');
                        var pointOneName = tokens[3];
                        var pointTwoName = tokens[5];
                        var pointOneCoords = _memo.ContainsKey(pointOneName) ? _memo[pointOneName] : FindCoords3(pointOneName);
                        var pointTwoCoords = _memo.ContainsKey(pointTwoName) ? _memo[pointTwoName] : FindCoords3(pointTwoName);
                        if (pointOneCoords == null && pointTwoCoords != null)
                        {
                            var coordsDelta = pointTwoCoords - goalCoords;
                            _memo.TryAdd(goal, goalCoords - coordsDelta);
                        }
                        else if (pointOneCoords != null && pointTwoCoords == null)
                        {
                            var coordsDelta = pointOneCoords - goalCoords;
                            _memo.TryAdd(goal, goalCoords - coordsDelta);
                        }
                        solvedLines.Add(line);
                    }
                    else
                    {
                        throw new Exception();
                    }
                }
                foreach (var line in solvedLines)
                {
                    _dict[goal].Remove(line);
                }
                if (_dict[goal].Count == 0)
                {
                    _dict.Remove(goal);
                }
                return _memo[goal];
            }

            foreach (var line in lines)
            {
                if (line.Contains("from"))
                {
                    var coordsAdjustment = StringParsing.GetCoordsFromString(line);
                    var pointName = line.Split(' ').Last();
                    var pointCoords = _memo.ContainsKey(pointName) ? _memo[pointName] : FindCoords3(pointName);
                    if (pointCoords == null)
                    {
                        return null;
                    }
                    _memo.TryAdd(goal, pointCoords + coordsAdjustment);
                }
                else if (line.Contains("between"))
                {
                    var tokens = line.Split(' ');
                    var pointOneName = tokens[3];
                    var pointTwoName = tokens[5];
                    var pointOneCoords = _memo.ContainsKey(pointOneName) ? _memo[pointOneName] : FindCoords3(pointOneName);
                    var pointTwoCoords = _memo.ContainsKey(pointTwoName) ? _memo[pointTwoName] : FindCoords3(pointTwoName);
                    if (pointOneCoords == null || pointTwoCoords == null)
                    {
                        return null;
                    }
                    _memo.TryAdd(goal, GridLocationHelper.GetPointBetween(pointOneCoords, pointTwoCoords));
                }
                else
                {
                    throw new Exception();
                }
            }

            _goesNowhere.Add(goal);
            return null;
        }

        private GridLocation<int> FindCoords2(string goal, HashSet<string> history)
        {
            if (_memo.ContainsKey(goal))
            {
                return _memo[goal];
            }
            if (_dict.ContainsKey(goal))
            {
                var lines2 = _dict[goal];
                if (lines2.Any(x => x.Contains("is at")))
                {
                    var line = lines2.First(x => x.Contains("is at"));
                    var coords = StringParsing.GetCoordsFromString(line);
                    _memo.Add(goal, coords);
                    return coords;
                }

                foreach (var line in lines2)
                {
                    if (history.Contains(line))
                    {
                        continue;
                    }
                    var newHistory = new HashSet<string>(history);
                    newHistory.Add(line);
                    if (line.Contains("from"))
                    {
                        var coordsAdjustment = StringParsing.GetCoordsFromString(line);
                        var pointName = line.Split(' ').Last();
                        var pointCoords = _memo.ContainsKey(pointName) ? _memo[pointName] : FindCoords2(pointName, newHistory);
                        if (pointCoords == null)
                        {
                            continue;
                        }
                        return pointCoords + coordsAdjustment;
                    }
                    else if (line.Contains("between"))
                    {
                        var tokens = line.Split(' ');
                        var pointOneName = tokens[3];
                        var pointTwoName = tokens[5];
                        var pointOneCoords = _memo.ContainsKey(pointOneName) ? _memo[pointOneName] : FindCoords2(pointOneName, newHistory);
                        var pointTwoCoords = _memo.ContainsKey(pointTwoName) ? _memo[pointTwoName] : FindCoords2(pointTwoName, newHistory);
                        if (pointOneCoords == null)
                        {
                            pointOneCoords = _memo.ContainsKey(pointOneName) ? _memo[pointOneName] : FindCoords2(pointOneName, newHistory);
                        }
                        if (pointOneCoords == null || pointTwoCoords == null)
                        {
                            continue;
                        }
                        return GridLocationHelper.GetPointBetween(pointOneCoords, pointTwoCoords);
                    }
                    else
                    {
                        throw new Exception();
                    }
                }
            }

            if (_inverseDict.ContainsKey(goal))
            {
                var lines = _inverseDict[goal];
                foreach (var line in lines)
                {
                    if (history.Contains(line))
                    {
                        continue;
                    }
                    var newHistory = new HashSet<string>(history);
                    newHistory.Add(line);
                    if (line.Contains("from"))
                    {
                        var coordsAdjustment = StringParsing.GetCoordsFromString(line);
                        var pointName = line.Split(' ').First();
                        var pointCoords = _memo.ContainsKey(pointName) ? _memo[pointName] : FindCoords2(pointName, newHistory);
                        if (pointCoords == null)
                        {
                            continue;
                        }
                        return pointCoords + (coordsAdjustment * -1);
                    }
                    else if (line.Contains("between"))
                    {
                        var tokens = line.Split(' ');
                        var otherPointNames = new List<string>() { tokens[0], tokens[3], tokens[5] };
                        otherPointNames.Remove(goal);

                        // we know we have 1 middle point (index 0) and one end point (index 1) and need to find the other end;
                        var middle = _memo.ContainsKey(otherPointNames[0]) ? _memo[otherPointNames[0]] : FindCoords2(otherPointNames[0], newHistory);
                        var start = _memo.ContainsKey(otherPointNames[1]) ? _memo[otherPointNames[1]] : FindCoords2(otherPointNames[1], newHistory);
                        if (middle == null)
                        {
                            middle = _memo.ContainsKey(otherPointNames[0]) ? _memo[otherPointNames[0]] : FindCoords2(otherPointNames[0], newHistory);
                        }
                        if (start == null || middle == null)
                        {
                            continue;
                        }
                        var delta = middle - start;
                        var goalCoords = middle + delta;
                        return goalCoords;
                    }
                    else
                    {
                        throw new Exception();
                    }
                }
            }

            return null;
        }
    }
}