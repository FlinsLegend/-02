namespace test;

public class MissionManager
{
     private Dictionary<int, Mission> _registry = new Dictionary<int, Mission>();
        private Queue<Mission> _normalQueue = new Queue<Mission>();
        private LinkedList<Mission> _urgentQueue = new LinkedList<Mission>();
        private Stack<Mission> _completedHistory = new Stack<Mission>();

        public event EventHandler<MissionEventArgs> OnMissionCompleted;
        public event EventHandler<MissionEventArgs> OnMissionCancelled;

        public void RegisterMission(Mission mission)
        {
            if (_registry.ContainsKey(mission.Id))
                throw new ArgumentException($"Задание с ID {mission.Id} уже существует!");

            _registry[mission.Id] = mission;
            mission.MissionCompleted += HandleMissionCompleted;
            mission.MissionCancelled += HandleMissionCancelled;

            if (mission.IsUrgent)
                InsertUrgentMission(mission);
            else
                _normalQueue.Enqueue(mission);

            Console.WriteLine($"[+] Зарегистрировано: {mission}");
        }

        private void InsertUrgentMission(Mission mission)
        {
            LinkedListNode<Mission> current = _urgentQueue.First;
            while (current != null && current.Value.Priority >= mission.Priority)
                current = current.Next;

            if (current == null)
                _urgentQueue.AddLast(mission);
            else
                _urgentQueue.AddBefore(current, mission);
        }

        public void ExecuteNext()
        {
            Mission nextMission = null;

            if (_urgentQueue.Count > 0)
            {
                nextMission = _urgentQueue.First.Value;
                _urgentQueue.RemoveFirst();
            }
            else if (_normalQueue.Count > 0)
            {
                nextMission = _normalQueue.Dequeue();
            }
            else
            {
                throw new InvalidOperationException("Очередь заданий пуста — нечего выполнять!");
            }

            if (nextMission.Status == MissionStatus.Cancelled)
            {
                Console.WriteLine($"[!] Задание {nextMission.Id} отменено, пропускаем.");
                ExecuteNext();
                return;
            }

            try
            {
                nextMission.Start();
                _completedHistory.Push(nextMission);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[!] Ошибка выполнения задания {nextMission.Id}: {ex.Message}");
            }
        }

        public void CancelMission(int id)
        {
            if (!_registry.TryGetValue(id, out Mission mission))
            {
                Console.WriteLine($"[!] Задание с ID {id} не найдено.");
                return;
            }

            try
            {
                mission.Cancel();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[!] Ошибка отмены: {ex.Message}");
            }
        }

        public Mission FindById(int id)
        {
            _registry.TryGetValue(id, out Mission mission);
            return mission;
        }

        public void RepeatLastCompleted()
        {
            if (_completedHistory.Count == 0)
            {
                Console.WriteLine("[!] История выполненных заданий пуста.");
                return;
            }

            Mission lastCompleted = _completedHistory.Pop();
            Mission repeated = CreateCopy(lastCompleted);
            RegisterMission(repeated);

            Console.WriteLine($"\n[↻] Повторное выполнение: {repeated.Name} (новый ID: {repeated.Id})\n");
            ExecuteNext();
        }

        private Mission CreateCopy(Mission original)
        {
            int newId = _registry.Count + 1;
            while (_registry.ContainsKey(newId)) newId++;

            if (original is RepairMission r)
                return new RepairMission(newId, r.Name, r.Priority, r.Duration, r.IsUrgent, r.Equipment);
            if (original is ResearchMission rs)
                return new ResearchMission(newId, rs.Name, rs.Priority, rs.Duration, rs.IsUrgent, rs.ResearchTopic);
            if (original is SupplyMission s)
                return new SupplyMission(newId, s.Name, s.Priority, s.Duration, s.IsUrgent, s.Resources, s.Weight);

            throw new InvalidOperationException("Неизвестный тип задания.");
        }

        private void HandleMissionCompleted(object sender, MissionEventArgs e) =>
            OnMissionCompleted?.Invoke(sender, e);

        private void HandleMissionCancelled(object sender, MissionEventArgs e) =>
            OnMissionCancelled?.Invoke(sender, e);
        
        public void PrintCompletedReport()
        {
            Console.WriteLine("\n=== ОТЧЁТ О ВЫПОЛНЕННЫХ ЗАДАНИЯХ ===");
            var completed = _registry.Values.Where(m => m.Status == MissionStatus.Completed);
            foreach (var m in completed)
                Console.WriteLine($"   {m}");
        }

        public void PrintMissionTypeCount()
        {
            Console.WriteLine("\n=== КОЛИЧЕСТВО ЗАДАНИЙ ПО ТИПАМ ===");
            var typeCounts = _registry.Values
                .GroupBy(m => m.GetType().Name)
                .Select(g => new { Type = g.Key, Count = g.Count() });

            foreach (var tc in typeCounts)
                Console.WriteLine($"   {tc.Type}: {tc.Count}");
        }

        public int GetTotalCompletedDuration()
        {
            return _registry.Values
                .Where(m => m.Status == MissionStatus.Completed)
                .Sum(m => m.Duration);
        }
    }
