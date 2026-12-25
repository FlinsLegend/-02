namespace test;

public abstract class Device : IRemoteControl
{
    public int Id { get; }
    public string Name { get; }
    public bool IsOn { get; private set; }
    public double PowerConsumption { get; }

    protected Device(int id, string name, double powerConsumption)
    {
        Id = id;
        Name = name;
        PowerConsumption = powerConsumption;
        IsOn = false;
    }

    public void TurnOn()
    {
        IsOn = true;
        Console.WriteLine($"[ВКЛ]  {Name} (ID: {Id})");
    }

    public void TurnOff()
    {
        IsOn = false;
        Console.WriteLine($"[ВЫКЛ] {Name} (ID: {Id})");
    }

    public override string ToString()
    {
        string status = IsOn ? "Работает" : "Выключено";
        return $"{Name} (ID: {Id}) | Статус: {status} | Мощность: {PowerConsumption} Вт";
    }
}
    
