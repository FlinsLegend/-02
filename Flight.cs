namespace test;

public class Flight
{
    public int Id { get; set; }
    public string DepartureCity { get; set; }
    public string ArrivalCity { get; set; }
    public string Airline { get; set; }
    public decimal TicketPrice { get; set; }
    public int TotalSeats { get; set; }
    public int BookedSeats { get; set; }
    public int Duration { get; set; } 
    public bool IsCancelled { get; set; }
    
    public int FreeSeats => TotalSeats - BookedSeats;
    
    public bool IsAvailable => !IsCancelled && BookedSeats < TotalSeats;
    
    public double OccupancyRate => (double)BookedSeats / TotalSeats;

    public override string ToString()
    {
        string status = IsCancelled ? "[ОТМЕНЁН] " : (BookedSeats == TotalSeats ? "[ЗАПОЛНЕН] " : "");
        return $"{status}ID: {Id} | {DepartureCity} -> {ArrivalCity} | {Airline} | Цена: {TicketPrice}р | Мест: {FreeSeats}/{TotalSeats} | Время: {Duration} мин";
    }
}

