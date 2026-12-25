namespace test;

public class Lamp : Device
{
    private int _brightness;
    public int Brightness
    {
        get => _brightness;
        set
        {
            if (value < 0 || value > 100)
                throw new ArgumentOutOfRangeException(nameof(Brightness), "Яркость должна быть от 0 до 100.");
            _brightness = value;
        }
    }

    public Lamp(int id, string name, double power, int brightness) 
        : base(id, name, power) 
    {
        Brightness = brightness;
    }

    public override string ToString() => base.ToString() + $" | Яркость: {Brightness}%";
}