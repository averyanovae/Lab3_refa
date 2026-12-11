static class ProgramHelper
{
    public static void LogResult(bool isWinningTeam, string teamName, int goalsFor, int goalsAgainst)
    {
        if (isWinningTeam)
            Console.WriteLine("Команда победила!");
        else
            Console.WriteLine("Команда проиграла.");

        Console.WriteLine($"Голы забитые командой {teamName}: {goalsFor}.");
        Console.WriteLine($"Голы пропущены: {goalsAgainst}");
    }
}