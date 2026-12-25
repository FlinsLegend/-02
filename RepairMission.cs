namespace test;

public class RepairMission : Mission
{
    public string Equipment { get; }

    public RepairMission(int id, string name, int priority, int duration, bool isUrgent, string equipment)
        : base(id, name, priority, duration, isUrgent)
    {
        Equipment = equipment;
    }

    public override void Execute()
    {
        Console.WriteLine($" Ремонт оборудования: {Equipment}");
    }

    public override void Cancel()
    {
        throw new InvalidOperationException($"Ремонтное задание '{Name}' (ID: {Id}) отменять запрещено!");
    }
}
