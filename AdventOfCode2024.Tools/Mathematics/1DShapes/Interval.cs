namespace AdventOfCode2024.Tools.Mathematics._1DShapes;

public class Interval : ICloneable
{
    public int Start { get; set; }

    public int Length { get; set; }

    public int End => Start + Length;

    public Interval(int start, int end)
    {
        Start = start;
        Length = end - start;
    }

    public Interval()
    {
    }

    // TODO: overlap, split on overlap etc.
    public bool HasOverlapWith(Interval other)
    {
        if (other.Start < Start && other.Start + other.Length > Start)
        {
            return true;
        }

        throw new NotImplementedException();
    }

    public List<Interval> Split(Interval other)
    {
        if (other.End < Start)
        {
            return new List<Interval>
            {
                other, this
            };
        }

        if (End < other.Start)
        {
            return new List<Interval>
            {
                this, other
            };
        }

        // one fully in other
        if (Start > other.Start && End < other.End)
        {
            return new List<Interval>
            {
                new Interval(other.Start, Start),
                this,
                new Interval(End, other.End)
            };
        }

        if (other.Start > Start && other.End < End)
        {
            return new List<Interval>
            {
                new Interval(Start, other.Start),
                other,
                new Interval(other.End, End)
            };
        }

        if (Start < other.Start)
        {

        }

        return new List<Interval>();
    }

    // Make sure this interval fits the given interval
    public Interval CutBy(Interval other)
    {
        int newStart = Start;
        int newEnd = 0;
        if (other.Start > Start)
        {
            newStart = other.Start;
        }

        if (other.End < End)
        {
            newEnd = other.End;
        }

        return new Interval(newStart, newEnd);
    }

    /// <inheritdoc />
    public object Clone() =>
        new Interval
        {
            Start = Start,
            Length = Length
        };
}
