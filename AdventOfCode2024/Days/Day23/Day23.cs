namespace AdventOfCode2024.Days.Day23;

using System.Collections.Generic;

public class Day23 : BaseDay
{
    /// <inheritdoc />
    public override string Part1()
    {
        List<Network> networks = new List<Network>();
        HashSet<string> computerNames = new HashSet<string>();
        foreach (string inputLine in InputLines)
        {
            var parts = inputLine.Split('-');
            networks.Add(new Network(parts[0], parts[1]));
            //networks.Add(new Network(parts[1], parts[0]));
            computerNames.Add(parts[0]);
            computerNames.Add(parts[1]);
        }


        Dictionary<string, List<string>> connectionsPerComputer = computerNames
            .ToDictionary(
                cn => cn,
                cn => networks
                    .Where(n => n.Computer1 == cn)
                    .Select(n => n.Computer2)
                    .Concat(
                        networks
                            .Where(n => n.Computer2 == cn)
                            .Select(n => n.Computer1))
                    .Distinct()
                    .ToList());

        HashSet<Game> uniqueGames = new HashSet<Game>();
        foreach (KeyValuePair<string, List<string>> connectionSet1 in connectionsPerComputer)
        {
            foreach (KeyValuePair<string, List<string>> connectionSet2 in connectionsPerComputer)
            {
                foreach (KeyValuePair<string, List<string>> connectionSet3 in connectionsPerComputer)
                {
                    if (connectionSet1.Key.Equals(connectionSet2.Key))
                    {
                        continue;
                    }

                    if (connectionSet1.Key.Equals(connectionSet3.Key))
                    {
                        continue;
                    }

                    if (connectionSet2.Key.Equals(connectionSet3.Key))
                    {
                        continue;
                    }

                    if (connectionSet1.Value.Contains(connectionSet2.Key))
                    {
                        if (connectionSet1.Value.Contains(connectionSet3.Key))
                        {
                            if (connectionSet2.Value.Contains(connectionSet3.Key))
                            {
                                Game game = new Game
                                {
                                    Computers = new List<string>
                                    {
                                        connectionSet1.Key,
                                        connectionSet2.Key,
                                        connectionSet3.Key
                                    }.OrderBy(pc => pc).ToList()
                                };
                                uniqueGames.Add(game);
                            }
                        }
                    }
                }
            }
        }

        return uniqueGames.Count(ug => ug.Computers.Any(c => c.StartsWith('t'))).ToString();
    }

    /// <inheritdoc />
    public override string Part2()
    {
        List<Network> networks = new List<Network>();
        HashSet<string> computerNames = new HashSet<string>();
        foreach (string inputLine in InputLines)
        {
            var parts = inputLine.Split('-');
            networks.Add(new Network(parts[0], parts[1]));
            //networks.Add(new Network(parts[1], parts[0]));
            computerNames.Add(parts[0]);
            computerNames.Add(parts[1]);
        }

        Dictionary<string, HashSet<string>> connectionsPerComputer = computerNames
            .ToDictionary(
                cn => cn,
                cn => networks
                    .Where(n => n.Computer1 == cn)
                    .Select(n => n.Computer2)
                    .Concat(
                        networks
                            .Where(n => n.Computer2 == cn)
                            .Select(n => n.Computer1))
                    .ToHashSet());

        HashSet<string> maxClique = [];
        BronKerbosch([], connectionsPerComputer.Keys.ToHashSet(), [], connectionsPerComputer, maxClique);

        return string.Join(",", maxClique.OrderBy(c => c));
    }

    private void BronKerbosch(HashSet<string> clique, HashSet<string> allVertices, HashSet<string> excluded, Dictionary<string, HashSet<string>> graph, HashSet<string> maxClique)
    {
        if (allVertices.Count == 0 && excluded.Count == 0)
        {
            if (clique.Count > maxClique.Count)
            {
                maxClique.Clear();
                maxClique.AddRange(clique);
            }

            return;
        }

        foreach (string vertex in allVertices)
        {
            clique.Add(vertex);
            if (!graph.TryGetValue(vertex, out HashSet<string>? neighbors))
            {
                neighbors = new HashSet<string>();
            }

            BronKerbosch(
                clique,
                new HashSet<string>(allVertices.Where(v => neighbors.Contains(v))),
                new HashSet<string>(excluded.Where(v => neighbors.Contains(v))),
                graph,
                maxClique
            );
            clique.Remove(vertex);
            allVertices.Remove(vertex);
            excluded.Add(vertex);
        }
    }

    private record struct Network(string Computer1, string Computer2);

    private class Game
    {
        public List<string> Computers { get; set; } = [];

        protected bool Equals(Game other)
        {
            foreach (string computer in Computers)
            {
                if (!other.Computers.Contains(computer))
                {
                    return false;
                }
            }

            return true;
        }

        /// <inheritdoc />
        public override bool Equals(object? obj)
        {
            if (obj is null) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != GetType()) return false;
            return Equals((Game) obj);
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            return Computers.Count + HashCode.Combine(Computers[0], Computers[1], Computers[2]);
        }

        public override string ToString()
        {
            return string.Join(",", Computers);
        }
    }
}
