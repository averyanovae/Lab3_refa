class Team
{
    private List<Player> players = new List<Player>();

    public string Name { get; set; }
    public int MatchesPlayed { get; set; }
    public int Wins { get; set; }
    public int Losses { get; set; }
    public int Draws { get; set; }
    public int GoalsScored { get; set; }
    public int GoalsConceded { get; set; }

    public void AddPlayer(Player player)
    {
        players.Add(player);
    }

    public void RemovePlayer(string name)
    {
        var foundPlayer = players.Find(p => p.Name.Equals(name));

        if (foundPlayer != null)
            players.Remove(foundPlayer);
    }

    public void UpdateResults(int goalsFor, int goalsAgainst)
    {
        GoalsScored += goalsFor;
        GoalsConceded += goalsAgainst;

        if (goalsFor > goalsAgainst)
            Wins++;
        else if (goalsFor < goalsAgainst)
            Losses++;
        else
            Draws++;

        MatchesPlayed++;
    }

    public override string ToString()
    {
        return $"Команда: {Name}\n" +
               $"Игры сыграно: {MatchesPlayed}\n" +
               $"Победы: {Wins}\n" +
               $"Проигрыши: {Losses}\n" +
               $"Ничьи: {Draws}";
    }
}