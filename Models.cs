namespace test;


public class Password
    {
        public string Value { get; }

        public Password(string value) => Value = value;

        public override string ToString() => $"\"{Value}\"";
    }

    public class Booking
    {
        public string GuestName { get; }
        public DateTime Date { get; }
        public int GuestCount { get; }

        public Booking(string guestName, DateTime date, int guestCount)
        {
            GuestName = guestName;
            Date = date;
            GuestCount = guestCount;
        }

        public override string ToString() =>
            $"Имя: \"{GuestName}\", Дата: {Date:dd.MM.yyyy}, Гостей: {GuestCount}";
    }
