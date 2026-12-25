namespace test;

public abstract class Mission
{
    public int Id { get; }
    public string Name { get; }
    public int Priority { get; }
    public int Duration { get; }
    public MissionStatus Status { get; protected set; }
    public bool IsUrgent { get; }

    public event EventHandler<MissionEventArgs> MissionCompleted;
    public event EventHandler<MissionEventArgs> MissionCancelled;

    protected Mission(int id, string name, int priority, int duration, bool isUrgent)
    {
        Id = id;
        Name = name;
        Priority = priority;
        Duration = duration;
        IsUrgent = isUrgent;
        Status = MissionStatus.Pending;
    }

    public abstract void Execute();

    public void Start()
    {
        if (Status != MissionStatus.Pending)
            throw new InvalidOperationException($"Задание {Id} нельзя запустить — статус: {Status}");

        Status = MissionStatus.InProgress;
        Console.WriteLine($"▶  Выполняется: {Name} (ID: {Id}, Приоритет: {Priority}, Длительность: {Duration} мин)");
        Execute();
        Status = MissionStatus.Completed;
        Console.WriteLine($"✓  Завершено: {Name}");
        MissionCompleted?.Invoke(this, new MissionEventArgs(this, $"Задание {Name} завершено"));
    }

    public virtual void Cancel()
    {
        if (Status != MissionStatus.Pending)
            throw new InvalidOperationException($"Задание {Id} нельзя отменить — статус: {Status}");

        Status = MissionStatus.Cancelled;
        Console.WriteLine($"✗  Отменено: {Name}");
        MissionCancelled?.Invoke(this, new MissionEventArgs(this, $"Задание {Name} отменено"));
    }

    public override string ToString() =>
        $"ID: {Id} | {Name} | Приоритет: {Priority} | {Duration} мин | {(IsUrgent ? "СРОЧНО" : "Обычное")} | {Status}";
}
