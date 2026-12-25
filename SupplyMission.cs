namespace test;

public class SupplyMission : Mission, ICancellable
{
    public string Resources { get; }
    public int Weight { get; }

    public SupplyMission(int id, string name, int priority, int duration, bool isUrgent, string resources, int weight)
        : base(id, name, priority, duration, isUrgent)
    {
        Resources = resources;
        Weight = weight;
    }

    public override void Execute()
    {
        Console.WriteLine($"   Доставка: {Resources} ({Weight} кг)");
    }
}