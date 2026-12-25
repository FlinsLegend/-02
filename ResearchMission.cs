namespace test;

public class ResearchMission : Mission, ICancellable
{
    public string ResearchTopic { get; }

    public ResearchMission(int id, string name, int priority, int duration, bool isUrgent, string topic)
        : base(id, name, priority, duration, isUrgent)
    {
        ResearchTopic = topic;
    }

    public override void Execute()
    {
        Console.WriteLine($" Исследование: {ResearchTopic}");
    }
}