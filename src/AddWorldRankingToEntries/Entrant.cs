using System;

namespace AddWorldRankingToEntries;

internal class Entrant
{
    public Entrant(string line, int lineNumber)
    {
        var values = line.Split(',');

        if (values.Length < 2)
        {
            throw new ApplicationException($"Line {lineNumber} does not contain player and state.");
        }

        Name = values[0].Trim();
        State = values[1].Trim();
        WorldRankingName = GetWorldRankingPlayerName(Name);
    }

    private static string GetWorldRankingPlayerName(string name)
    {
        return name switch
        {
            "Ed Wilson" => "Edward Wilson",
            "Mike Gidding" => "Michael Gidding",
            "Judy Nicholls" => "Judith Nicholls",

            _ => name
        };
    }

    public string Name { get; }
    public string State { get; }
    public int DGrade { get; set; }
    public string WorldRankingName { get; }
}