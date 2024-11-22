namespace AdventOfCode2024.Tools.GameOfLife;

public class GameOfLifeGridOld
{
    public GameOfLifeCell[,] Cells;

    private int _xSize;
    private int _ySize;

    public GameOfLifeGridOld(int xSize, int ySize)
    {
        _xSize = xSize;
        _ySize = ySize;

        Cells = new GameOfLifeCell[xSize, ySize];
    }

    public void Tick()
    {
        bool[,] newStates = new bool[_xSize, _ySize];

        for (int x = 0; x < _xSize; x++)
        {
            for (int y = 0; y < _ySize; y++)
            {
                int aliveNeighbours = CountAliveNeighbours(x, y);
                    
                newStates[x, y] = Cells[x, y].Tick(aliveNeighbours);
            }
        }

        for (int x = 0; x < _xSize; x++)
        {
            for (int y = 0; y < _ySize; y++)
            {
                Cells[x, y].IsAlive = newStates[x, y];
            }
        }
    }

    private int CountAliveNeighbours(int x, int y)
    {
        int aliveNeighbours = 0;

        if (x > 0)
        {
            if (y > 0)
            {
                aliveNeighbours += Cells[x - 1, y - 1].IsAlive ? 1 : 0;
            }

            aliveNeighbours += Cells[x - 1, y].IsAlive ? 1 : 0;

            if (y < _ySize)
            {
                aliveNeighbours += Cells[x - 1, y + 1].IsAlive ? 1 : 0;
            }
        }

        if (y > 0)
        {
            aliveNeighbours += Cells[x, y - 1].IsAlive ? 1 : 0;
        }

        if (y < _ySize)
        {
            aliveNeighbours += Cells[x, y + 1].IsAlive ? 1 : 0;
        }

        if (x < _xSize)
        {
            if (y > 0)
            {
                aliveNeighbours += Cells[x + 1, y - 1].IsAlive ? 1 : 0;
            }

            aliveNeighbours += Cells[x + 1, y].IsAlive ? 1 : 0;

            if (y < _ySize)
            {
                aliveNeighbours += Cells[x + 1, y + 1].IsAlive ? 1 : 0;
            }
        }

        return aliveNeighbours;
    }
}