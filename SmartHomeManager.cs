namespace test;

public class SmartHomeManager
{
    private readonly List<Device> _devices = new List<Device>();

        public void AddDevice(Device device) => _devices.Add(device);

        public void ToggleDevice(int id, bool turnOn)
        {
            var device = _devices.FirstOrDefault(d => d.Id == id);
            if (device == null)
            {
                Console.WriteLine($"Устройство с ID {id} не найдено.");
                return;
            }
            if (turnOn) device.TurnOn(); 
            else device.TurnOff();
        }

        public void PrintWorkingDevices()
        {
            Console.WriteLine("\n--- Работающие устройства ---");
            var working = _devices.Where(d => d.IsOn).ToList();
            if (working.Count == 0) 
            { 
                Console.WriteLine("Нет работающих устройств."); 
                return; 
            }
            foreach (var d in working) Console.WriteLine(d);
        }

        public double CalculateTotalPowerConsumption()
            => _devices.Where(d => d.IsOn).Sum(d => d.PowerConsumption);

        public void SetAllLampsBrightness(int brightness)
        {
            Console.WriteLine($"\n--- Яркость всех ламп -> {brightness}% ---");
            foreach (var lamp in _devices.OfType<Lamp>())
            {
                try { lamp.Brightness = brightness; Console.WriteLine($"{lamp.Name}: {lamp.Brightness}%"); }
                catch (ArgumentOutOfRangeException ex) { Console.WriteLine($"Ошибка {lamp.Name}: {ex.Message}"); }
            }
        }

        public void SetAllAirConditionersTemperature(int temperature)
        {
            Console.WriteLine($"\n--- Температура всех кондиционеров -> {temperature}°C ---");
            foreach (var ac in _devices.OfType<AirConditioner>())
            {
                try { ac.Temperature = temperature; Console.WriteLine($"{ac.Name}: {ac.Temperature}°C"); }
                catch (ArgumentOutOfRangeException ex) { Console.WriteLine($"Ошибка {ac.Name}: {ex.Message}"); }
            }
        }

        public void SetAllTelevisionsChannel(int channel)
        {
            Console.WriteLine($"\n--- Канал всех телевизоров -> {channel} ---");
            foreach (var tv in _devices.OfType<Television>())
            {
                try { tv.ChannelNumber = channel; Console.WriteLine($"{tv.Name}: канал {tv.ChannelNumber}"); }
                catch (ArgumentOutOfRangeException ex) { Console.WriteLine($"Ошибка {tv.Name}: {ex.Message}"); }
            }
        }
    }
    
