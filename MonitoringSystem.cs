namespace test;

public class MonitoringSystem
{
    private Dictionary<int, Server> _servers = new Dictionary<int, Server>();
        private List<string> _log = new List<string>();

        // Добавление сервера
        public void AddServer(Server server)
        {
            if (_servers.ContainsKey(server.Id))
            {
                Console.WriteLine($"Сервер с ID {server.Id} уже существует.");
                return;
            }

            _servers[server.Id] = server;

            // Подписка на события
            server.CpuOverload += OnCpuOverload;
            server.MemoryOverload += OnMemoryOverload;
            server.ServerOffline += OnServerOffline;
            server.ServerRecovered += OnServerRecovered;

            AddLog($"Добавлен сервер: {server.IpAddress}");
        }

        // Удаление сервера
        public void RemoveServer(int id)
        {
            if (!_servers.ContainsKey(id))
            {
                Console.WriteLine($"Сервер с ID {id} не найден.");
                return;
            }

            Server server = _servers[id];

            // Отписка от событий
            server.CpuOverload -= OnCpuOverload;
            server.MemoryOverload -= OnMemoryOverload;
            server.ServerOffline -= OnServerOffline;
            server.ServerRecovered -= OnServerRecovered;

            _servers.Remove(id);
            AddLog($"Удалён сервер: {server.IpAddress}");
        }

        // Обновление показателей сервера
        public void UpdateServerMetrics(int id, double cpu, double memory, bool isOnline)
        {
            if (!_servers.ContainsKey(id))
            {
                Console.WriteLine($"Сервер с ID {id} не найден.");
                return;
            }

            _servers[id].UpdateMetrics(cpu, memory, isOnline);
        }

        // Поиск по IP
        public Server FindByIp(string ipAddress)
        {
            foreach (var server in _servers.Values)
            {
                if (server.IpAddress == ipAddress)
                    return server;
            }
            return null;
        }

        // Просмотр журнала
        public void ShowLog()
        {
            Console.WriteLine("\n=== ЖУРНАЛ СОБЫТИЙ ===");
            if (_log.Count == 0)
            {
                Console.WriteLine("Журнал пуст.");
                return;
            }
            foreach (var entry in _log)
                Console.WriteLine(entry);
        }

        // Обработчики событий
        private void OnCpuOverload(object sender, ServerEventArgs e)
        {
            AddLog($"[ВНИМАНИЕ] {e.Message}");
        }

        private void OnMemoryOverload(object sender, ServerEventArgs e)
        {
            AddLog($"[ВНИМАНИЕ] {e.Message}");
        }

        private void OnServerOffline(object sender, ServerEventArgs e)
        {
            AddLog($"[КРИТИЧНО] {e.Message}");
        }

        private void OnServerRecovered(object sender, ServerEventArgs e)
        {
            AddLog($"[ИНФО] {e.Message}");
        }

}
   private void AddLog(string message)
{
    string entry = $"[{DateTime.Now:HH:mm:ss}] {message}";
    _log.Add(entry);
    Console.WriteLine(entry);
}
