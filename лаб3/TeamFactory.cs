class TeamFactory
{
    public static Team CreateTeam(string name)
    {
        return new Team
        {
            Name = name
        };
    }

    public static Player CreatePlayer(
        string name,
        int age,
        double height,
        double weight)
    {
        return new Player
        {
            Name = name,
            Age = age,
            Height = height,
            Weight = weight
        };
    }
}