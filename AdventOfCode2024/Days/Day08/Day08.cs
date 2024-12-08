namespace AdventOfCode2024.Days.Day08;

public class Day08 : BaseDay
{
    /// <inheritdoc />
    public override string Part1()
    {
        List<Vector2Int> allLocations = new List<Vector2Int>();

        List<IGrouping<char, Antenna>> antennaGroups = InputAsGrid
            .Where(er => er.Item != '.')
            .Select(er => new Antenna(er.Position, er.Item))
            .GroupBy(er => er.Letter)
            .ToList();

        foreach (IGrouping<char, Antenna> antennaGroup in antennaGroups)
        {
            foreach ((Antenna? antenna1, Antenna? antenna2) in antennaGroup.SelectMany((first, i) => antennaGroup.Skip(i + 1).Select(second => (first, second))))
            {
                Vector2Int direction = antenna2.Location - antenna1.Location;
                
                var location1 = antenna2.Location + direction;
                var location2 = antenna1.Location - direction;

                allLocations.Add(location1);
                allLocations.Add(location2);
            }
        }

        int antiNodesInBounds = allLocations
            .Where(InputAsGrid.Bounds.IsInRectangle)
            .Distinct()
            .Count();

        return antiNodesInBounds.ToString();
    }

    /// <inheritdoc />
    public override string Part2()
    {
        HashSet<Vector2Int> allLocations = new HashSet<Vector2Int>();

        List<IGrouping<char, Antenna>> antennaGroups = InputAsGrid
            .Where(er => er.Item != '.')
            .Select(er => new Antenna(er.Position, er.Item))
            .GroupBy(er => er.Letter)
            .ToList();

        foreach (IGrouping<char, Antenna> antennaGroup in antennaGroups)
        {
            foreach ((Antenna? antenna1, Antenna? antenna2) in antennaGroup.SelectMany((first, i) => antennaGroup.Skip(i + 1).Select(second => (first, second))))
            {
                Vector2Int direction = antenna2.Location - antenna1.Location;
                allLocations.Add(antenna1.Location);
                allLocations.Add(antenna2.Location);

                Vector2Int location1 = antenna2.Location + direction;
                while (InputAsGrid.Bounds.IsInRectangle(location1))
                {
                    allLocations.Add(location1);
                    location1 += direction;
                }
                
                Vector2Int location2 = antenna1.Location - direction;
                while (InputAsGrid.Bounds.IsInRectangle(location2))
                {
                    allLocations.Add(location2);
                    location2 -= direction;
                }
            }
        }

        int antiNodesInBounds = allLocations.Count;

        return antiNodesInBounds.ToString();
    }

    private record Antenna(Vector2Int Location, char Letter);
}
