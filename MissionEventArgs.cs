namespace test;

public class MissionEventArgs
{
    public Mission Mission { get; set; }
    public string Message { get; set; }

    public MissionEventArgs(Mission mission, string message)
    {
        Mission = mission;
        Message = message;
    }
}
