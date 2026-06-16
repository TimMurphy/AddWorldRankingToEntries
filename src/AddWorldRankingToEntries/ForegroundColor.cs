using System;

namespace AddWorldRankingToEntries;

internal class ForegroundColor : IDisposable
{
    private readonly ConsoleColor _previousColour;
    public ForegroundColor(ConsoleColor newColour)
    {
        _previousColour = Console.ForegroundColor;
        Console.ForegroundColor = newColour;
    }
    public void Dispose()
    {
        Console.ForegroundColor = _previousColour;
    }
}