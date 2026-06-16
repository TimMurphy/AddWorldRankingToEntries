using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AddWorldRankingToEntries;

internal static class Program
{
    private static async Task Main(string[] args)
    {
#if DEBUG
        if (args.Length == 0)
        {
            args =
            [
                @"C:\Users\tim\Google Drive\Croquet\2025\Women's Entries.csv",
                @"C:\Users\tim\Google Drive\Croquet\2025\Rankings @ 18-02-2025 22-06.csv"
            ];
        }
#endif
        try
        {
            ValidateArguments(args, out var entriesFileName, out var worldRankingFileName);

            var entries = ReadEntriesAsync(entriesFileName);
            var worldRankings = ReadWorldRankingsAsync(worldRankingFileName);

            Task.WaitAll(entries, worldRankings);

            var missingWorldRankings = UpdateEntries(entries.Result, worldRankings.Result);

            if (missingWorldRankings > 0)
            {
                throw new ApplicationException($"There are {missingWorldRankings} players without a world ranking.");
            }

            await WriteEntriesAsync(entriesFileName, entries.Result);

            Console.WriteLine();
            Console.WriteLine($"Updated '{entriesFileName}' with DGrade from '{worldRankingFileName}'");

            Environment.Exit(0);
        }
        catch (Exception exception)
        {
            using (new ForegroundColor(ConsoleColor.Red))
            {
                Console.WriteLine();
                Console.WriteLine(exception.Message);
                Console.WriteLine();

                if (exception.GetType() != typeof(ApplicationException))
                {
                    Console.WriteLine(exception);
                    Console.WriteLine();
                }
            }

            Environment.Exit(1);
        }
    }

    private static Task WriteEntriesAsync(string entriesFileName, Entrant[] entrants)
    {
        return File.WriteAllLinesAsync(
            entriesFileName,
            entrants
                .OrderByDescending(e => e.DGrade)
                .Select(e => $"{e.Name}, {e.State}, {e.DGrade}")
        );
    }

    private static int UpdateEntries(Entrant[] entries, WorldRanking[] worldRankings)
    {
        var missingWorldRankings = 0;

        for (var index = 0; index < entries.Length; index++)
        {
            var entrant = entries[index];
            var worldRanking =
                worldRankings.SingleOrDefault(worldRanking => worldRanking.Player == entries[index].WorldRankingName);

            if (worldRanking is null)
            {
                missingWorldRankings++;

                using (new ForegroundColor(ConsoleColor.Red))
                {
                    Console.WriteLine($"Cannot find world ranking for '{entrant.Name}' who is on line '{index + 1}'");
                }
            }
            else
            {
                entrant.DGrade = worldRanking.DGrade;
            }
        }

        return missingWorldRankings;
    }

    private static async Task<Entrant[]> ReadEntriesAsync(string entriesFileName)
    {
        var lines = await File.ReadAllLinesAsync(entriesFileName);

        return lines
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select((line, index) => new Entrant(line, index + 1))
            .ToArray();
    }

    private static async Task<WorldRanking[]> ReadWorldRankingsAsync(string worldRankingsFileName)
    {
        var lines = await File.ReadAllLinesAsync(worldRankingsFileName);

        return lines
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select((line, index) => new WorldRanking(line, index + 1))
            .ToArray();
    }

    private static void ValidateArguments(string[] args, out string entriesFileName, out string worldRankingsFileName)
    {
        if (args.Length != 2)
        {
            throw new ApplicationException("Usage: AddWorldRankingToEntries <entries file> <world rankings file>");
        }

        entriesFileName = args[0];
        worldRankingsFileName = args[1];

        if (!File.Exists(entriesFileName))
        {
            throw new ApplicationException($"Entries file '{entriesFileName}' cannot be found.");
        }

        if (!File.Exists(worldRankingsFileName))
        {
            throw new ApplicationException($"World rankings file '{worldRankingsFileName}' cannot be found.");
        }
    }
}