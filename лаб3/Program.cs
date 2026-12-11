class Program
{
    static void Main(string[] args)
    {
        Team teamA = TeamFactory.CreateTeam("Спартак");
        Team teamB = TeamFactory.CreateTeam("Зенит");

        teamA.AddPlayer(
            TeamFactory.CreatePlayer(
                "Иван Иванов",
                28,
                1.85,
                80
            )
        );

        teamB.AddPlayer(
            TeamFactory.CreatePlayer(
                "Алексей Петров",
                30,
                1.80,
                75
            )
        );     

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
        int roundedPercentage = (int)Math.Round(winPercentage);

        PerformanceLevel performance;

        if (roundedPercentage >= 70)
        {
            performance = new HighPerformance();
        }
        else if (roundedPercentage >= 50)
        {
            performance = new MediumPerformance();
        }
        else
        {
            performance = new LowPerformance();
        }

        performance.Show();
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