namespace AdventOfCode2024.Days.Day21;

using Tools.Enums;

public class Day21 : BaseDay
{
    private readonly Dictionary<StateCacheKey, long> _seenStates = new Dictionary<StateCacheKey, long>();

    public override string Part1()
    {
        long totalCost = 0;

        foreach (string line in InputAsStrings)
        {
            const string padConfig = "789456123X0A";
            Vector2Int currentPos = new Vector2Int(2, 3);

            long currentCost = 0;
            foreach (char c in line)
            {
                int index = padConfig.IndexOf(c);
                Vector2Int targetPos = new Vector2Int(index % 3, index / 3);

                currentCost += CheapestMainButtonPad(currentPos, targetPos, 3);
                currentPos = targetPos;
            }

            long complexity = line.ExtractNumbers()[0];
            totalCost += currentCost * complexity;
        }

        return totalCost.ToString();
    }

    public override string Part2()
    {
        _seenStates.Clear();
        long totalCost = 0;

        foreach (string line in InputAsStrings)
        {
            const string padConfig = "789456123X0A";
            Vector2Int currentPos = new Vector2Int(2, 3);

            long currentCost = 0;
            foreach (char c in line)
            {
                int index = padConfig.IndexOf(c);
                Vector2Int targetPos = new Vector2Int(index % 3, index / 3);

                currentCost += CheapestMainButtonPad(currentPos, targetPos, 26);
                currentPos = targetPos;
            }

            long complexity = line.ExtractNumbers()[0];
            totalCost += currentCost * complexity;
        }

        return totalCost.ToString();
    }

    private long CheapestMainButtonPad(Vector2Int current, Vector2Int target, int robotCount)
    {
        long result = long.MaxValue;
        var queue = new Queue<Path>();
        queue.Enqueue(new Path(current, ""));

        while (queue.Count > 0)
        {
            Path path = queue.Dequeue();
            if (path.Position == target)
            {
                long robotResult = CheapestRobotChain(path.ButtonPresses + 'A', robotCount);
                result = Math.Min(result, robotResult);
                continue;
            }

            if (path.Position == new Vector2Int(0, 3))
            {
                continue;
            }

            if (path.Position.X < target.X)
            {
                queue.Enqueue(new Path(path.Position + Direction.Right.Forwards(), path.ButtonPresses + '>'));
            }
            else if (path.Position.X > target.X)
            {
                queue.Enqueue(new Path(path.Position + Direction.Left.Forwards(), path.ButtonPresses + '<'));
            }

            if (path.Position.Y < target.Y)
            {
                queue.Enqueue(new Path(path.Position + Direction.Down.Forwards(), path.ButtonPresses + 'v'));
            }
            else if (path.Position.Y > target.Y)
            {
                queue.Enqueue(new Path(path.Position + Direction.Up.Forwards(), path.ButtonPresses + '^'));
            }
        }

        return result;
    }

    private long CheapestRobotChain(string presses, int robotCount)
    {
        // you are the final robot
        if (robotCount == 1)
        {
            return presses.Length;
        }

        long result = 0;
        const string padConfig = "X^A<v>";

        Vector2Int currentPos = new Vector2Int(2, 0);
        foreach (char c in presses)
        {
            int index = padConfig.IndexOf(c);
            Vector2Int targetPos = new Vector2Int(index % 3, index / 3);
            result += CheapestRobotPath(currentPos, targetPos, robotCount);
            currentPos = targetPos;
        }

        return result;
    }

    private long CheapestRobotPath(Vector2Int currentPos, Vector2Int targetPos, int robotCount)
    {
        var state = new StateCacheKey(currentPos, targetPos, robotCount);
        if (_seenStates.TryGetValue(state, out long storedStatePath))
        {
            return storedStatePath;
        }

        long result = long.MaxValue;

        var queue = new Queue<Path>();
        queue.Enqueue(new Path(currentPos, ""));

        while (queue.Count > 0)
        {
            Path path = queue.Dequeue();
            if (path.Position == targetPos)
            {
                long robotResult = CheapestRobotChain(path.ButtonPresses + 'A', robotCount - 1);
                result = Math.Min(result, robotResult);
                continue;
            }

            if (path.Position == Vector2Int.Zero)
            {
                continue;
            }

            if (path.Position.X < targetPos.X)
            {
                queue.Enqueue(new Path(path.Position + Direction.Right.Forwards(), path.ButtonPresses + '>'));
            }
            else if (path.Position.X > targetPos.X)
            {
                queue.Enqueue(new Path(path.Position + Direction.Left.Forwards(), path.ButtonPresses + '<'));
            }

            if (path.Position.Y < targetPos.Y)
            {
                queue.Enqueue(new Path(path.Position + Direction.Down.Forwards(), path.ButtonPresses + 'v'));
            }
            else if (path.Position.Y > targetPos.Y)
            {
                queue.Enqueue(new Path(path.Position + Direction.Up.Forwards(), path.ButtonPresses + '^'));
            }

            /*
            foreach (Direction direction in Enum.GetValues<Direction>())
            {
                if (direction == Direction.None)
                {
                    continue;
                }

                Vector2Int newPos = path.Position + direction.Forwards();
                if (newPos.X < 0 || newPos.X > 1 || newPos.Y < 0 || newPos.Y > 2)
                {
                    continue;
                }

                queue.Enqueue(new CheapPath(newPos, path.ButtonPresses + DirectionToSymbol[direction]));
            }
            */
        }

        _seenStates[state] = result;

        return result;
    }

    private readonly record struct Path(Vector2Int Position, string ButtonPresses);

    private readonly record struct StateCacheKey(Vector2Int CurrentPos, Vector2Int TargetPos, int RobotCount);

    /*
    /// <inheritdoc />
    public override string Part1()
    {
        long totalMoves = 0;

        foreach (string inputLine in InputAsStrings)
        {
            var myPad = new ButtonPad
            {
                Name = "MyPad",
                ControlledBy = null,
                Buttons = new Dictionary<Vector2Int, char>
                {
                    {new Vector2Int(1, 0), '^' },
                    {new Vector2Int(2, 0), 'A' },

                    {new Vector2Int(0, 1), '<' },
                    {new Vector2Int(1, 1), 'v' },
                    {new Vector2Int(2, 1), '>' },
                },
                InitialArmPosition = new Vector2Int(2, 0)
            };
            myPad.Initialize();

            var robot2Pad = new ButtonPad
            {
                Name = "Robot2Pad",
                ControlledBy = myPad,
                Buttons = new Dictionary<Vector2Int, char>
                {
                    {new Vector2Int(1, 0), '^' },
                    {new Vector2Int(2, 0), 'A' },

                    {new Vector2Int(0, 1), '<' },
                    {new Vector2Int(1, 1), 'v' },
                    {new Vector2Int(2, 1), '>' },
                },
                InitialArmPosition = new Vector2Int(2, 0)
            };
            robot2Pad.Initialize();

            var robot1Pad = new ButtonPad
            {
                Name = "Robot1Pad",
                ControlledBy = robot2Pad,
                Buttons = new Dictionary<Vector2Int, char>
                {
                    {new Vector2Int(1, 0), '^' },
                    {new Vector2Int(2, 0), 'A' },

                    {new Vector2Int(0, 1), '<' },
                    {new Vector2Int(1, 1), 'v' },
                    {new Vector2Int(2, 1), '>' },
                },
                InitialArmPosition = new Vector2Int(2, 0)
            };
            robot1Pad.Initialize();

            var mainPad = new ButtonPad
            {
                Name = "MainPad",
                ControlledBy = robot1Pad,
                Buttons = new Dictionary<Vector2Int, char>
                {
                    {new Vector2Int(0, 0), '7'},
                    {new Vector2Int(1, 0), '8'},
                    {new Vector2Int(2, 0), '9'},

                    {new Vector2Int(0, 1), '4'},
                    {new Vector2Int(1, 1), '5'},
                    {new Vector2Int(2, 1), '6'},
                    
                    {new Vector2Int(0, 2), '1'},
                    {new Vector2Int(1, 2), '2'},
                    {new Vector2Int(2, 2), '3'},
                    
                    {new Vector2Int(1, 3), '0'},
                    {new Vector2Int(2, 3), 'A'}
                },
                InitialArmPosition = new Vector2Int(2, 3)
            };
            mainPad.Initialize();

            long padMoves = 0;
            foreach (char c in inputLine)
            {
                padMoves += MoveArm(mainPad, mainPad.Buttons.First(b => b.Value == c).Key, robot1Pad);
            }

            Console.WriteLine(padMoves);
            padMoves *= inputLine.ExtractNumbers()[0];
            totalMoves += padMoves;




            /*
            var initialState = new State
            {
                ButtonsPressed = 0,
                MainPadPosition = mainPad.InitialArmPosition,
                Robot1PadPosition = robot1Pad.InitialArmPosition,
                Robot2PadPosition = robot2Pad.InitialArmPosition,
                MyPadPosition = myPad.InitialArmPosition
            };
            ////


}

        return totalMoves.ToString();
    }

    private int MoveArm(ButtonPad deepestPad, Vector2Int target, ButtonPad controlPad)
    {
        // user pad just moves to target and presses it
        if (deepestPad.ControlledBy is null)
        {
            return 1;
        }

        int totalMoves = 0;
        List<Vector2Int> path = deepestPad.GetShortestPath(target);
        for (var i = 0; i < path.Count; i++)
        {
            Direction direction = Directions[path[i] - deepestPad.CurrentArmPosition];
            deepestPad.CurrentArmPosition = path[i];

            char symbol = DirectionToSymbol[direction];

            if (controlPad.ControlledBy is not null)
            {
                int moves = MoveArm(
                    controlPad,
                    controlPad.Buttons.First(b => b.Value == symbol).Key,
                    controlPad.ControlledBy);
                totalMoves += moves;

                moves = MoveArm(
                    controlPad,
                    controlPad.Buttons.First(b => b.Value == 'A').Key,
                    controlPad.ControlledBy);

                totalMoves += moves;
            }
            else
            {
                // user pad arrow
                totalMoves++;

                Console.Write(symbol);

                /*
                // user pad move to arrow
                Vector2Int controlTarget = controlPad.Buttons.First(b => b.Value == symbol).Key;
                List<Vector2Int> controlPath = controlPad.GetShortestPath(controlTarget);
                totalMoves += controlPath.Count;

                controlPad.CurrentArmPosition = controlTarget;

                // user pad move to A
                controlTarget = controlPad.Buttons.First(b => b.Value == 'A').Key;
                controlPath = controlPad.GetShortestPath(controlTarget);
                totalMoves++;
                /////
            }
        }

        return totalMoves;
    }

    /// <inheritdoc />
    public override string Part2()
    {
        return "";
    }

    private class ButtonPad
    {
        public string Name { get; set; }

        public required ButtonPad? ControlledBy { get; init; }

        public required Dictionary<Vector2Int, char> Buttons { get; init; }

        public required Vector2Int InitialArmPosition { get; set; }

        public Vector2Int CurrentArmPosition { get; set; }

        public AStarSolver2D Solver { get; private set; }

        public List<Vector2Int> GetShortestPath(Vector2Int to)
        {
            Solver.Reset();

            Solver.StartPos = CurrentArmPosition;
            Solver.EndPos = to;
            List<GridCell2D> gridCell2Ds = Solver.Solve();
            gridCell2Ds.Reverse();
            return gridCell2Ds.Skip(1).Select(s => s.Position).ToList();
        }

        public void Initialize()
        {
            List<Vector2Int> buttonPositions = Buttons.Select(b => b.Key).ToList();
            Solver = new AStarSolver2D(buttonPositions.Max(bp => bp.X) + 1, buttonPositions.Max(bp => bp.Y) + 1);
            Solver.SetWalkable(buttonPositions);
            Solver.WalkDiagonal = false;

            CurrentArmPosition = InitialArmPosition;
        }
    }

    private struct State
    {
        public int ButtonsPressed { get; set; }

        public Vector2Int MainPadPosition { get; set; }

        public Vector2Int Robot1PadPosition { get; set; }
        
        public Vector2Int Robot2PadPosition { get; set; }

        public Vector2Int MyPadPosition { get; set; }
    }

    private static readonly Dictionary<Vector2Int, Direction> Directions = new Dictionary<Vector2Int, Direction>
    {
        {new Vector2Int(0, -1), Direction.Up},
        {new Vector2Int(0, 1), Direction.Down},
        {new Vector2Int(-1, 0), Direction.Left},
        {new Vector2Int(1, 0), Direction.Right}
    };

    private static readonly Dictionary<Direction, char> DirectionToSymbol = new Dictionary<Direction, char>
    {
        {Direction.Up, '^' },
        {Direction.Down, 'v' },
        {Direction.Right, '>' },
        {Direction.Left, '<' },
    };
    */
}
