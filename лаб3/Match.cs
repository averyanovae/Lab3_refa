class Match
{
    public DateTime Date { get; set; }
    public Team HomeTeam { get; set; }
    public Team AwayTeam { get; set; }
    public int HomeGoals { get; set; }
    public int AwayGoals { get; set; }

    public void PlayMatch()
    {
        Random rnd = new Random();

        HomeGoals = rnd.Next(0, 8);
        AwayGoals = rnd.Next(0, 8);

        HomeTeam.UpdateResults(HomeGoals, AwayGoals);
        AwayTeam.UpdateResults(AwayGoals, HomeGoals);
    }

    public void PrintScore()
    {
        Console.WriteLine($"{HomeTeam.Name}: {HomeGoals} vs {AwayTeam.Name}: {AwayGoals}");
    }
}