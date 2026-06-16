using System;

namespace AddWorldRankingToEntries;

internal class WorldRanking
{
    public WorldRanking(string line, int lineNumber)
    {
        var values = line.Split(',');

        if (values.Length != 2)
        {
            throw new ApplicationException($"Line {lineNumber} does not contain player and world ranking.");
        }

        Player = values[0].Trim();
        DGrade = int.Parse(values[1].Trim());
    }
    
    public string Player { get; set; }
    public int DGrade { get; set; }
}