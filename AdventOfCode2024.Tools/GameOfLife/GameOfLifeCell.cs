namespace AdventOfCode2024.Tools.GameOfLife;

public abstract class GameOfLifeCell
{
    public int DeathBelow;

    public int DeathAbove;

    public int LiveAt;

    public bool IsAlive { get; set; }

    public virtual bool Tick(int aliveNeighbours)
    {
        if (IsAlive)
        {
            if (aliveNeighbours < DeathBelow || aliveNeighbours > DeathAbove)
            {
                return false;
            }
        }
        else
        {
            if (aliveNeighbours >= LiveAt)
            {
                return true;
            }
        }

        return IsAlive;
    }
}