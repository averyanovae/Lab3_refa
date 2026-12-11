static class TeamResultHelper
{
    public static void PrintTeamResult(bool isWinningTeam, string teamName, int goalsFor, int goalsAgainst)
    {
        if (isWinningTeam)
            Console.WriteLine("Команда победила!");
        else
            Console.WriteLine("Команда проиграла.");

        Console.WriteLine($"Голы забитые командой {teamName}: {goalsFor}.");
        Console.WriteLine($"Голы пропущены: {goalsAgainst}");
    }
}