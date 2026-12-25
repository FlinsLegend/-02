namespace test;

public class AirConditioner : Device
{
    private int _temperature;
    public int Temperature
    {
        get => _temperature;
        set
        {
            if (value < 16 || value > 30)
                throw new ArgumentOutOfRangeException(nameof(Temperature), "Температура должна быть от 16 до 30 °C.");
            _temperature = value;
        }
    }

    public AirConditioner(int id, string name, double power, int temperature) 
        : base(id, name, power) 
    {
        Temperature = temperature;
    }

    public override string ToString() => base.ToString() + $" | Температура: {Temperature}°C";
}