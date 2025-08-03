namespace AI_Exercises;

public class GameItem
{
    public string name;
    public string description;
    public float weight;

    public GameItem() : this("Undefined", "Undefined", 0)
    {
        // Console.WriteLine("Вызван конструктор: GameItem()");
    }

    public GameItem(string name) : this(name, "Undefined", 0)
    {
        Console.WriteLine($"Вызван конструктор: GameItem(name = \"{name}\")");
    }

    public GameItem(string name, string description, float weight)
    {
        this.name = name;
        this.description = description;
        this.weight = weight;
        Console.WriteLine($"Вызван конструктор: GameItem(name = \"{name}\", description = \"{description}\", weight = {weight})");
    }
}