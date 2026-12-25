namespace test;

public class Television : Device
{
    private int _channelNumber;
    public int ChannelNumber
    {
        get => _channelNumber;
        set
        {
            if (value < 1 || value > 99)
                throw new ArgumentOutOfRangeException(nameof(ChannelNumber), "Номер канала должен быть от 1 до 99.");
            _channelNumber = value;
        }
    }

    public Television(int id, string name, double power, int channel) 
        : base(id, name, power) 
    {
        ChannelNumber = channel;
    }

    public override string ToString() => base.ToString() + $" | Канал: {ChannelNumber}";
}