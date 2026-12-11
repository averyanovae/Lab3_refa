class Team
{
    private List<Player> teamPlayers = new List<Player>();

    public string Name { get; set; }
    public int MatchesPlayed { get; set; }
    public int Wins { get; set; }
    public int Losses { get; set; }
    public int Draws { get; set; }
    public int GoalsScored { get; set; }
    public int GoalsConceded { get; set; }

    public void AddPlayer(Player player)
    {
        teamPlayers.Add(player);
    }

    public void RemovePlayer(string name)
    {
        var playerToRemove = teamPlayers.Find(p => p.Name.Equals(name));

        if (playerToRemove != null)
            teamPlayers.Remove(playerToRemove);
    }

    public void UpdateResults(int scoredGoals, int concededGoals)
    {
        GoalsScored += scoredGoals;
        GoalsConceded += concededGoals;

        if (scoredGoals > concededGoals)
            Wins++;
        else if (scoredGoals < concededGoals)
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