namespace AdventOfCode2024.Tools.GameOfLife;

using Grids;

public class GameOfLifeGrid
{
    public int DeathBelow { get; set; }

    public int LifeAbove { get; set; }

    public Grid2D<GameOfLifeCellStruct> Grid { get; set; }

    public GameOfLifeGrid(int width, int height)
    {
        Grid = new Grid2D<GameOfLifeCellStruct>(width, height);
    }
}

public struct GameOfLifeCellStruct
{
    public bool IsAlive { get; set; }
}