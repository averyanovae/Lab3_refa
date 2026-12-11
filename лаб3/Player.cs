class Player
{
    public string Name { get; set; }
    public int Age { get; set; }
    public double Height { get; set; }
    public double Weight { get; set; }
    public bool IsCaptain { get; set; }

    public void DisplayInfo()
    {
        Console.WriteLine($"Имя игрока: {Name}, Возраст: {Age}, Рост: {Height}m, Вес: {Weight}kg");
    }
}