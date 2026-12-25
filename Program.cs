using test;

//3

SmartHomeManager home = new SmartHomeManager();

    home.AddDevice(new Lamp(1, "Торшер в гостиной", 60, 80));
    home.AddDevice(new Lamp(2, "Настольная лампа", 15, 50));
    home.AddDevice(new AirConditioner(3, "Кондиционер в спальне", 1500, 22));
    home.AddDevice(new AirConditioner(4, "Кондиционер на кухне", 2000, 24));
    home.AddDevice(new Television(5, "Smart TV Samsung", 120, 1));
    home.AddDevice(new Television(6, "Телевизор LG", 90, 5));

   
    home.ToggleDevice(1, true);
    home.ToggleDevice(3, true);
    home.ToggleDevice(5, true);

    home.PrintWorkingDevices();
    Console.WriteLine($"\nОбщая мощность работающих устройств: {home.CalculateTotalPowerConsumption()} Вт");

    home.SetAllLampsBrightness(100);
    home.SetAllAirConditionersTemperature(20);
    home.SetAllTelevisionsChannel(10);

  
    Console.WriteLine("\n--- Проверка валидации ---");
    home.SetAllTelevisionsChannel(105); 

    Console.WriteLine("\nОбщая мощность после изменений: " + home.CalculateTotalPowerConsumption() + " Вт");

  




//4


    var editor = new DocumentEditor();

    while (true)
    {
        Console.WriteLine("\n--- Меню ---");
        Console.WriteLine("1 — Добавить текст");
        Console.WriteLine("2 — Удалить последнее слово");
        Console.WriteLine("3 — Очистить документ");
        Console.WriteLine("4 — Отменить (Undo)");
        Console.WriteLine("5 — Повторить (Redo)");
        Console.WriteLine("6 — Показать документ");
        Console.WriteLine("0 — Выход");
        Console.Write("Выбор: ");

        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                Console.Write("Введите текст: ");
                editor.AddText(Console.ReadLine());
                break;
            case "2":
                editor.DeleteLastWord();
                break;
            case "3":
                editor.Clear();
                break;
            case "4":
                editor.Undo();
                break;
            case "5":
                editor.Redo();
                break;
            case "6":
                editor.ShowDocument();
                break;
            case "0":
                return;
            default:
                Console.WriteLine("Неверный выбор.");
                break;
        }
    }
    




//5

  static void Main(string[] args)
        {
            int minLength = 8;

            Validator<Password> passwordValidator = new Validator<Password>();

            // Анонимный метод — использует локальную переменную minLength
            passwordValidator.AddRule("MinLength", delegate (Password p)
            {
                if (p.Value.Length >= minLength) return null;
                return new ValidationResult("MinLength",
                    $"Пароль должен содержать минимум {minLength} символов (сейчас {p.Value.Length})");
            });

            // Обычный метод
            passwordValidator.AddRule("HasDigit", CheckHasDigit);

            // Анонимный метод
            passwordValidator.AddRule("HasUpperCase", delegate (Password p)
            {
                foreach (char c in p.Value)
                    if (char.IsUpper(c)) return null;
                return new ValidationResult("HasUpperCase", "Нужна заглавная буква");
            });

            // Лямбда-выражение
            passwordValidator.AddRule("NotEmpty", p => string.IsNullOrEmpty(p.Value)
                ? new ValidationResult("NotEmpty", "Пароль пустой") : null);

            // Динамический массив паролей
            List<Password> passwords = new List<Password>
            {
                new Password("short"),
                new Password("Normal1Pass"),
                new Password("nodigit"),
                new Password("")
            };

            foreach (var pwd in passwords)
            {
                Console.Write($"Пароль {pwd}: ");
                List<ValidationResult> errors = passwordValidator.Validate(pwd);
                Console.WriteLine(errors.Count == 0 ? "OK" : string.Join(", ", errors));
            }

            Console.WriteLine("\nУдаляем HasDigit");
            passwordValidator.RemoveRule("HasDigit");
            Console.WriteLine("Осталось: " + string.Join(", ", passwordValidator.GetNames()));

            Console.WriteLine("\n=== ВАЛИДАТОР БРОНИРОВАНИЯ ===\n");

            Validator<Booking> bookingValidator = new Validator<Booking>();

            bookingValidator.AddRule("DateNotInPast", CheckDateNotInPast);

            // Анонимный метод
            bookingValidator.AddRule("PositiveGuests", delegate (Booking b)
            {
                return b.Guests > 0 ? null : new ValidationResult("PositiveGuests", "Гостей > 0");
            });

            // Лямбда-выражение
            bookingValidator.AddRule("NotEmptyName", b => string.IsNullOrEmpty(b.Name)
                ? new ValidationResult("NotEmptyName", "Имя пустое") : null);

            // Динамический массив бронирований
            List<Booking> bookings = new List<Booking>
            {
                new Booking("Иван", DateTime.Today.AddDays(5), 2),
                new Booking("", DateTime.Today, 0),
                new Booking("Пётр", DateTime.Today.AddDays(-1), 1)
            };

            foreach (var b in bookings)
            {
                Console.Write($"Бронь {b}: ");
                List<ValidationResult> errors = bookingValidator.Validate(b);
                Console.WriteLine(errors.Count == 0 ? "OK" : string.Join(", ", errors));
            }

            Console.ReadKey();
        }

        static ValidationResult CheckHasDigit(Password p)
        {
            foreach (char c in p.Value)
                if (char.IsDigit(c)) return null;
            return new ValidationResult("HasDigit", "Нужна цифра");
        }

        static ValidationResult CheckDateNotInPast(Booking b)
        {
            if (b.Date >= DateTime.Today) return null;
            return new ValidationResult("DateNotInPast", "Дата не может быть в прошлом");
        }
    
  //   6
  
  
         List<Server> servers = new List<Server>();

            // 1. Добавление серверов
            Console.WriteLine("=== ДОБАВЛЕНИЕ СЕРВЕРОВ ===\n");
            servers.Add(new Server(1, "192.168.1.1", 50, 60, true));
            servers.Add(new Server(2, "192.168.1.2", 45, 70, true));
            servers.Add(new Server(3, "192.168.1.3", 30, 50, true));

            foreach (var s in servers) Console.WriteLine(s);


            Console.WriteLine("\n=== ОБНОВЛЕНИЕ ПОКАЗАТЕЛЕЙ ===\n");
            FindById(servers, 1).UpdateMetrics(95, 60, true);   
            FindById(servers, 2).UpdateMetrics(50, 90, true);  
            FindById(servers, 3).UpdateMetrics(40, 50, false);  

            // 3. Восстановление сервера
            Console.WriteLine("\n=== ВОССТАНОВЛЕНИЕ ===\n");
            FindById(servers, 3).UpdateMetrics(40, 50, true);   

            // 4. Поиск по IP
            Console.WriteLine("\n=== ПОИСК ПО IP ===\n");
            Server found = FindByIp(servers, "192.168.1.2");
            Console.WriteLine(found != null ? $"Найден: {found}" : "Сервер не найден.");

            // 5. Удаление сервера
            Console.WriteLine("\n=== УДАЛЕНИЕ СЕРВЕРА ===\n");
            Server toRemove = FindById(servers, 2);
            if (toRemove != null)
            {
                servers.Remove(toRemove);
                Console.WriteLine($"Сервер {toRemove.IpAddress} удалён из списка.");
            }

            // Итоговый список
            Console.WriteLine("\nОставшиеся серверы:");
            foreach (var s in servers) Console.WriteLine(s);

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        

        static Server FindById(List<Server> list, int id)
        {
            foreach (var s in list)
                if (s.Id == id) return s;
            
            Console.WriteLine($"Сервер с ID {id} не найден!");
            return null;
        }

        // Поиск сервера по IP
        static Server FindByIp(List<Server> list, string ipAddress)
        {
            foreach (var s in list)
                if (s.IpAddress == ipAddress) return s;
            
            return null;
        }


//7 
List<Flight> flights = new  List<Flight>
            {
                new Flight { Id = 1, DepartureCity = "Москва", ArrivalCity = "Санкт-Петербург", Airline = "Аэрофлот", TicketPrice = 5000, TotalSeats = 150, BookedSeats = 100, Duration = 90, IsCancelled = false },
                new Flight { Id = 2, DepartureCity = "Москва", ArrivalCity = "Казань", Airline = "S7", TicketPrice = 4500, TotalSeats = 120, BookedSeats = 120, Duration = 120, IsCancelled = false }, // Заполнен
                new Flight { Id = 3, DepartureCity = "Москва", ArrivalCity = "Сочи", Airline = "Победа", TicketPrice = 3500, TotalSeats = 180, BookedSeats = 50, Duration = 160, IsCancelled = true },  // Отменён
                new Flight { Id = 4, DepartureCity = "Санкт-Петербург", ArrivalCity = "Москва", Airline = "Аэрофлот", TicketPrice = 5200, TotalSeats = 150, BookedSeats = 140, Duration = 95, IsCancelled = false }, // >80%
                new Flight { Id = 5, DepartureCity = "Казань", ArrivalCity = "Москва", Airline = "S7", TicketPrice = 4800, TotalSeats = 120, BookedSeats = 110, Duration = 115, IsCancelled = false },
                new Flight { Id = 6, DepartureCity = "Сочи", ArrivalCity = "Москва", Airline = "Уральские авиалинии", TicketPrice = 4000, TotalSeats = 160, BookedSeats = 20, Duration = 155, IsCancelled = false },
                new Flight { Id = 7, DepartureCity = "Москва", ArrivalCity = "Екатеринбург", Airline = "Аэрофлот", TicketPrice = 7000, TotalSeats = 150, BookedSeats = 145, Duration = 180, IsCancelled = false }, // >80%
                new Flight { Id = 8, DepartureCity = "Екатеринбург", ArrivalCity = "Москва", Airline = "Победа", TicketPrice = 6500, TotalSeats = 180, BookedSeats = 180, Duration = 175, IsCancelled = false }, // Заполнен
                new Flight { Id = 9, DepartureCity = "Москва", ArrivalCity = "Новосибирск", Airline = "S7", TicketPrice = 9000, TotalSeats = 120, BookedSeats = 30, Duration = 240, IsCancelled = false },
                new Flight { Id = 10, DepartureCity = "Новосибирск", ArrivalCity = "Москва", Airline = "S7", TicketPrice = 8500, TotalSeats = 120, BookedSeats = 10, Duration = 230, IsCancelled = true }, // Отменён
                new Flight { Id = 11, DepartureCity = "Москва", ArrivalCity = "Калининград", Airline = "Аэрофлот", TicketPrice = 6000, TotalSeats = 150, BookedSeats = 130, Duration = 190, IsCancelled = false }, // >80%
                new Flight { Id = 12, DepartureCity = "Калининград", ArrivalCity = "Москва", Airline = "Уральские авиалинии", TicketPrice = 5800, TotalSeats = 160, BookedSeats = 80, Duration = 185, IsCancelled = false },
                new Flight { Id = 13, DepartureCity = "Москва", ArrivalCity = "Минеральные Воды", Airline = "Победа", TicketPrice = 4200, TotalSeats = 180, BookedSeats = 170, Duration = 150, IsCancelled = false }, // >80%
                new Flight { Id = 14, DepartureCity = "Минеральные Воды", ArrivalCity = "Москва", Airline = "Аэрофлот", TicketPrice = 4600, TotalSeats = 150, BookedSeats = 5, Duration = 145, IsCancelled = false },
                new Flight { Id = 15, DepartureCity = "Москва", ArrivalCity = "Самара", Airline = "S7", TicketPrice = 3800, TotalSeats = 120, BookedSeats = 120, Duration = 110, IsCancelled = true } // Отменён и заполнен
            };
 
            Console.WriteLine("1. Рейсы из Москвы:");
            var fromMoscow = flights.Where(f => f.DepartureCity == "Москва");
            PrintFlights(fromMoscow);
            Console.WriteLine("\n2. Рейсы со свободными местами:");
            var withFreeSeats = flights.Where(f => f.FreeSeats > 0);
            PrintFlights(withFreeSeats);

            Console.WriteLine("\n3. Три самых дешёвых доступных рейса:");
            var cheapestAvailable = flights
                .Where(f => f.IsAvailable)
                .OrderBy(f => f.TicketPrice)
                .Take(3);
            PrintFlights(cheapestAvailable);
            Console.WriteLine("\n4. Рейс с максимальной продолжительностью:");
            var longestFlight = flights.OrderByDescending(f => f.Duration).First();
            Console.WriteLine($"   {longestFlight}\n");

            Console.WriteLine("5. Уникальные авиакомпании:");
            var uniqueAirlines = flights.Select(f => f.Airline).Distinct();
            Console.WriteLine($"   {string.Join(", ", uniqueAirlines)}\n");

            Console.WriteLine("6. Средняя стоимость билетов (неотменённые):");
            decimal avgPrice = flights.Where(f => !f.IsCancelled).Average(f => f.TicketPrice);
            Console.WriteLine($"   {avgPrice:F2} руб.\n");
            
            Console.WriteLine("7. Общее кол-во свободных мест (неотменённые):");
            int totalFreeSeats = flights.Where(f => !f.IsCancelled).Sum(f => f.FreeSeats);
            Console.WriteLine($"   {totalFreeSeats} мест\n");

            Console.WriteLine("8. Есть ли полностью заполненные рейсы?");
            bool hasFullyBooked = flights.Any(f => f.BookedSeats == f.TotalSeats);
            Console.WriteLine($"   {hasFullyBooked}\n");
            Console.WriteLine("9. Отменённые рейсы:");
            var cancelled = flights.Where(f => f.IsCancelled);
            PrintFlights(cancelled);
            
            Console.WriteLine("\n10. Рейсы с заполненностью > 80%:");
            var highOccupancy = flights.Where(f => f.OccupancyRate > 0.8);
            PrintFlights(highOccupancy);


            Console.WriteLine("\n11. Сортировка по цене, затем по времени:");
            var sorted = flights.OrderBy(f => f.TicketPrice).ThenBy(f => f.Duration);
            PrintFlights(sorted);
            
            Console.WriteLine("\n12. Информация о доступных рейсах:");
            var availableInfo = flights
                .Where(f => f.IsAvailable)
                .Select(f => new 
                { 
                    f.Airline, 
                    Route = $"{f.DepartureCity} -> {f.ArrivalCity}", 
                    f.FreeSeats 
                });
            
            foreach (var info in availableInfo)
            {
                Console.WriteLine($"   {info.Airline} | {info.Route} | Свободно мест: {info.FreeSeats}");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();

        static void PrintFlights(IEnumerable<Flight> query)
        {
            foreach (var f in query)
                Console.WriteLine($"   {f}");
        }

//8
    
  List<Mission> missions = new List<Mission>();
            missions.Add(new RepairMission(1, "Ремонт солнечной панели", 10, 60, true, "Солнечная панель"));
            missions.Add(new ResearchMission(2, "Изучение микрогравитации", 5, 120, false, "Микрогравитация"));
            missions.Add(new SupplyMission(3, "Доставка кислорода", 8, 45, true, "Кислород", 500));
            missions.Add(new ResearchMission(4, "Эксперимент с растениями", 3, 90, false, "Растения"));
            missions.Add(new RepairMission(5, "Ремонт двигателя", 10, 180, false, "Двигатель"));
            missions.Add(new SupplyMission(6, "Доставка воды", 6, 30, false, "Вода", 1000));
            missions.Add(new ResearchMission(7, "Анализ космической пыли", 4, 150, true, "Космическая пыль"));
            missions.Add(new RepairMission(8, "Замена фильтра", 7, 40, false, "Воздушный фильтр"));

            Console.WriteLine("=== СПИСОК ЗАДАНИЙ ===\n");
            foreach (var m in missions)
                Console.WriteLine(m);

            
            Console.WriteLine("\n=== ВЫПОЛНЕНИЕ ЗАДАНИЙ ===\n");
            foreach (var m in missions)
            {
                try
                {
                    m.Start();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[!] Ошибка: {ex.Message}");
                }
            }
            
            Console.WriteLine("\n=== ОТМЕНА ЗАДАНИЯ ===\n");
            Mission toCancel = missions.FirstOrDefault(m => m.Id == 4);
            if (toCancel != null)
            {
                try
                {
                    toCancel.Cancel();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[!] {ex.Message}");
                }
            }

           
            Console.WriteLine("\n=== ПОПЫТКА ОТМЕНЫ РЕМОНТНОГО ЗАДАНИЯ ===\n");
            Mission repair = missions.FirstOrDefault(m => m.Id == 1);
            if (repair != null)
            {
                try
                {
                    repair.Cancel();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[!] {ex.Message}");
                }
            }

           
            Console.WriteLine("\n=== LINQ-ОТЧЁТЫ ===\n");

           
            Console.WriteLine("Количество заданий по типам:");
            var typeCounts = missions.GroupBy(m => m.GetType().Name)
                                     .Select(g => new { Type = g.Key, Count = g.Count() });
            foreach (var tc in typeCounts)
                Console.WriteLine($"  {tc.Type}: {tc.Count}");

            
            int totalDuration = missions.Where(m => m.Status == MissionStatus.Completed)
                                        .Sum(m => m.Duration);
            Console.WriteLine($"\nОбщая продолжительность выполненных работ: {totalDuration} мин");

           
            Console.WriteLine("\nВыполненные задания:");
            var completed = missions.Where(m => m.Status == MissionStatus.Completed);
            foreach (var m in completed)
                Console.WriteLine($"  {m.Name} ({m.Duration} мин)");

            
            Console.WriteLine("\nОтменённые задания:");
            var cancelled = missions.Where(m => m.Status == MissionStatus.Cancelled);
            foreach (var m in cancelled)
                Console.WriteLine($"  {m.Name}");
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        
    