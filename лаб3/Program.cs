class Program
{
    static void Main(string[] args)
    {
        Team teamA = new Team { Name = "Спартак" };
        Team teamB = new Team { Name = "Зенит" };

        teamA.AddPlayer(new Player
        {
            Name = "Иван Иванов",
            Age = 28,
            Height = 1.85,
            Weight = 80
        });

        teamB.AddPlayer(new Player
        {
            Name = "Алексей Петров",
            Age = 30,
            Height = 1.80,
            Weight = 75
        });

        Match match = new Match()
        {
            Date = new DateTime(),
            HomeTeam = teamA,
            AwayTeam = teamB
        };

        match.PlayMatch();
        match.PrintScore();

        ShowTeamPerformance(
            teamA.Wins,
            teamA.Losses,
            teamA.Draws
        );

        PrintMatchReport(
            match.Date,
            match.HomeTeam,
            match.AwayTeam,
            match.HomeGoals,
            match.AwayGoals
        );

        TeamResultHelper.PrintTeamResult(
            true,
            teamA.Name,
            match.HomeGoals,
            match.AwayGoals
        );

        TeamResultHelper.PrintTeamResult(
            false,
            teamB.Name,
            match.AwayGoals,
            match.HomeGoals
        );
    }

    static void ShowTeamPerformance(int wins, int losses, int draws)
    {
        if (wins + losses + draws == 0)
        {
            Console.WriteLine("Нет матчей");
            return;
        }

        float winPercentage =
            ((float)wins / (wins + losses)) * 100f;

        ShowPerformance(winPercentage);

    }

    static void ShowPerformance(float winPercentage)
    {
        switch ((int)Math.Round(winPercentage))
        {
            case var x when x >= 70:
                Console.WriteLine("Высокая производительность команды.");
                break;

            case var y when y >= 50 && y <= 69:
                Console.WriteLine("Средняя производительность команды.");
                break;

            default:
                Console.WriteLine("Низкая производительность команды.");
                break;
        }
    }

    static void PrintMatchReport(
        DateTime dateOfMatch,
        Team homeTeam,
        Team awayTeam,
        int homeGoals,
        int awayGoals)
    {
        Console.WriteLine(
            $"Отчет о матче {homeTeam.Name} против " +
            $"{awayTeam.Name} ({dateOfMatch.ToShortDateString()}):"
        );

        PrintTeamResult(homeTeam.Name, homeGoals, awayGoals);
        PrintTeamResult(awayTeam.Name, awayGoals, homeGoals);
    }
    static void PrintTeamResult(string teamName, int goalsFor, int goalsAgainst)
    {
        Console.WriteLine(
            $"{teamName} забили {goalsFor}, пропустили {goalsAgainst}."
        );
    }
}