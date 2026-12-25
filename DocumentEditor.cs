namespace test;

public class DocumentEditor
{
        private string _text = "";
        private Stack<string> _undoStack = new Stack<string>();
        private Stack<string> _redoStack = new Stack<string>();

        
        private void SaveState()
        {
            _undoStack.Push(_text);
            _redoStack.Clear(); 
        }

        
        public void AddText(string text)
        {
            SaveState();
            _text += (_text.Length > 0 ? " " : "") + text;
            Console.WriteLine($"Добавлено: \"{text}\"");
        }

        
        public void DeleteLastWord()
        {
            if (string.IsNullOrWhiteSpace(_text))
            {
                Console.WriteLine("Документ пуст — нечего удалять.");
                return;
            }

            SaveState();
            var parts = _text.TrimEnd().Split(' ');
            Array.Resize(ref parts, parts.Length - 1);
            _text = string.Join(" ", parts);
            Console.WriteLine("Последнее слово удалено.");
        }

       
        public void Clear()
        {
            if (_text.Length == 0)
            {
                Console.WriteLine("Документ уже пуст.");
                return;
            }

            SaveState();
            _text = "";
            Console.WriteLine("Документ очищен.");
        }

        
        public void Undo()
        {
            if (_undoStack.Count == 0)
            {
                Console.WriteLine("Нечего отменять — история пуста.");
                return;
            }

            _redoStack.Push(_text);
            _text = _undoStack.Pop();
            Console.WriteLine("Отмена выполнена.");
        }

        
        public void Redo()
        {
            if (_redoStack.Count == 0)
            {
                Console.WriteLine("Нечего повторять — история повтора пуста.");
                return;
            }

            _undoStack.Push(_text);
            _text = _redoStack.Pop();
            Console.WriteLine("Повтор выполнен.");
        }

        
        public void ShowDocument()
        {
            Console.WriteLine($"[Документ]: \"{_text}\"");
            Console.WriteLine($"  (undo: {_undoStack.Count}, redo: {_redoStack.Count})");
        }
    }
