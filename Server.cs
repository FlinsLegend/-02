namespace test;

public class Server
{
    public string Message { get; }
        public ServerEventArgs(string message) => Message = message;
        
        public int Id { get; }
        public string IpAddress { get; }
        public double CpuLoad { get; private set; }
        public double MemoryLoad { get; private set; }
        public bool IsOnline { get; private set; }

        
        public event EventHandler<ServerEventArgs> CpuOverload;
        public event EventHandler<ServerEventArgs> MemoryOverload;
        public event EventHandler<ServerEventArgs> ServerOffline;
        public event EventHandler<ServerEventArgs> ServerRecovered;

        public Server(int id, string ipAddress, double cpuLoad, double memoryLoad, bool isOnline)
        {
            Id = id;
            IpAddress = ipAddress;
            CpuLoad = cpuLoad;
            MemoryLoad = memoryLoad;
            IsOnline = isOnline;
        }

        // Обновление показателей
        public void UpdateMetrics(double newCpu, double newMemory, bool newIsOnline)
        {
            // Проверка CPU
            if (newCpu > 90 && CpuLoad <= 90)
                CpuOverload?.Invoke(this, new ServerEventArgs($"Сервер {IpAddress}: перегрузка CPU {newCpu}%"));
            CpuLoad = newCpu;

            // Проверка памяти
            if (newMemory > 85 && MemoryLoad <= 85)
                MemoryOverload?.Invoke(this, new ServerEventArgs($"Сервер {IpAddress}: перегрузка памяти {newMemory}%"));
            MemoryLoad = newMemory;

            // Проверка доступности
            if (!newIsOnline && IsOnline)
                ServerOffline?.Invoke(this, new ServerEventArgs($"Сервер {IpAddress} перешёл в офлайн"));
            else if (newIsOnline && !IsOnline)
                ServerRecovered?.Invoke(this, new ServerEventArgs($"Сервер {IpAddress} восстановил работу"));
            IsOnline = newIsOnline;
        }

        public override string ToString() =>
            $"ID: {Id}, IP: {IpAddress}, CPU: {CpuLoad}%, RAM: {MemoryLoad}%, Статус: {(IsOnline ? "Онлайн" 
                : "Офлайн")}";
    }
