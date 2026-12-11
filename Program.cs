//List<int> ball = new List<int> { 2, 3, 4, 1, 5, 4, 3, 2, 1, 5 };
//Console.WriteLine("Все оценки:");
//foreach (var i in ball)
//{
 //   Console.Write(i + " ");
//}
//int max = ball[0];  
//int min = ball[0];  

//for (int i = 0; i < ball.Count; i++)
//{
  //  if (max < ball[i])
  //  {
      //  max = ball[i];
   // }

  //  if (min > ball[i])
  //  {
        //min = ball[i];
  //  }
//}
//Console.WriteLine($"Максимальное число: {max}");
//Console.WriteLine($"Минимальное число: {min}");
//int sum = 0;
//for (int i = 0; i < ball.Count; i++)
//{
//    sum += ball[i];
//}
//double average = (double)sum / ball.Count;
//Console.WriteLine($"Средний балл: {average}");

//for (int i = ball.Count - 1; i >= 0; i--)
//{
 //   if (ball[i] == 2)
  //  {
  //      ball.RemoveAt(i);
  //  }
//}
//Console.WriteLine("Оценки после удаления двоек:");
//foreach (var i in ball)
//{
  //  Console.Write(i + " ");

  //Stack<string> history = new Stack<string>();

 // while (true)
 // {
  // Console.WriteLine("\n--- Меню ---");
  // Console.WriteLine("1. Открыть страницу");
  // Console.WriteLine("2. Назад");
  // Console.WriteLine("3. Текущая страница");
  // Console.WriteLine("4. Выход");
  // Console.Write("Выбор: ");
  // string choice = Console.ReadLine();

   //switch (choice)
   //{
   // case "1":
   //  Console.Write("Введите название страницы: ");
     //string page = Console.ReadLine();
    // history.Push(page);
    // Console.WriteLine($"Открыта страница: {page}");
    // break;

    //case "2":
    // if (history.Count > 1)
    // {
    //  history.Pop(); 
   //   string previous = history.Peek(); 
   //   Console.WriteLine($"Возврат на страницу: {previous}");
    // }
    // else if (history.Count == 1)
     //{
    //  history.Pop();
    //  Console.WriteLine("Вы на главной странице (история пуста).");
   //  }
   //  else
    // {
     // Console.WriteLine("Нечего возвращать — история пуста.");
   //  }
   //  break;

   // case "3":
   //  if (history.Count > 0)
     // Console.WriteLine($"Текущая страница: {history.Peek()}");
     //else
    //  Console.WriteLine("Ни одна страница не открыта.");
    // break;

   // case "4":
   //  return;

  //  default:
    // Console.WriteLine("Неверный выбор.");
    // break;
  // }
  //}






//LinkedList<string> playlist = new LinkedList<string>();
//LinkedListNode<string> current = null;


//while (true)
//{
  //  Console.WriteLine("\n=== ПЛЕЙЛИСТ ===");
  //  Console.WriteLine("1. Добавить песню в конец");
  //  Console.WriteLine("2. Выбрать текущую песню");
  //  Console.WriteLine("3. Next (следующая)");
   // Console.WriteLine("4. Previous (предыдущая)");
   // Console.WriteLine("5. Вставить песню после текущей");
   // Console.WriteLine("6. Показать плейлист");
   // Console.WriteLine("7. Выход");
  //  Console.Write("Выбор: ");
  //  string choice = Console.ReadLine();

  //  switch (choice)
    //{
     //   case "1":
           // Console.Write("Название песни: ");
          //  string song = Console.ReadLine();
        //    playlist.AddLast(song);
       //     if (current == null) current = playlist.First;
      //      Console.WriteLine($"Добавлена: {song}");
      //      break;

     //   case "2":
           // Console.Write("Введите номер песни: ");
           // if (int.TryParse(Console.ReadLine(), out int num) &&
           //     num >= 1 && num <= playlist.Count)
          //  {
             //   current = playlist.First;
             //   for (int i = 1; i < num; i++)
             //       current = current.Next;
             //   Console.WriteLine($"Текущая: {current.Value}");
          //  }
          //  else
             //   Console.WriteLine("Неверный номер.");

         //   break;

      //  case "3":
          //  if (current == null)
          //  {
          //      Console.WriteLine("Плейлист пуст.");
          //  }
          //  else if (current.Next != null)
           // {
           //     current = current.Next;
            //    Console.WriteLine($"Следующая: {current.Value}");
           // }
           // else
            //{
          //      Console.WriteLine("Это последняя песня.");
          //  }

           // break;

      //  case "4":
        //    if (current == null)
          //  {
            //    Console.WriteLine("Плейлист пуст.");
          //  }
           // else if (current.Previous != null)
          //  {
            //    current = current.Previous;
             //   Console.WriteLine($"Предыдущая: {current.Value}");
           // }
           // else
            //{
           //     Console.WriteLine("Это первая песня.");
          //  }

           // break;

        //case "5":
           // if (current == null)
            //{
              //  Console.Write("Название новой песни: ");
              //  string newSong = Console.ReadLine();
              //  playlist.AddFirst(newSong);
              //  current = playlist.First;
              //  Console.WriteLine($"Добавлена: {newSong}");
          //  }
          //  else
        //    {
             //   Console.Write("Название новой песни: ");
             //   string newSong = Console.ReadLine();
             //   playlist.AddAfter(current, newSong);
              //  Console.WriteLine($"Вставлена после \"{current.Value}\": {newSong}");
        //    }

        //    break;

       // case "6":
          //  if (playlist.Count == 0)
         //   {
             //   Console.WriteLine("Плейлист пуст.");
        //    }
         //   else
           // {
             //  Console.WriteLine("\n--- Плейлист ---");  
              //  int i = 1;
              //  var node = playlist.First;
        
               // while (node != null)
               // {
                 //   string marker = (node == current) ? " <- текущая" : "";
              //      Console.WriteLine($"{i}. {node.Value}{marker}");
              //      node = node.Next;
              //      i++;
             //   }
              //  Console.WriteLine("----------------");  
        //    }
       //     break;
     //   case "7":
        //    return;

    //    default:
    //        Console.WriteLine("Неверный выбор.");
     //       break;
  //  }
//}


using test;

Dictionary<int, Student> students = new Dictionary<int, Student>();
            int nextId = 1;
            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("\n=== УПРАВЛЕНИЕ СТУДЕНТАМИ ===");
                Console.WriteLine("1. Добавить студента");
                Console.WriteLine("2. Найти по ID");
                Console.WriteLine("3. Удалить по ID");
                Console.WriteLine("4. Вывести всех студентов");
                Console.WriteLine("5. Выход");
                Console.Write("Выбор: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": 
                        Console.Write("Имя: ");
                        string name = Console.ReadLine();
                        Console.Write("Возраст: ");
                        int age = int.Parse(Console.ReadLine());
                        Console.Write("Средний балл: ");
                        double grade = double.Parse(Console.ReadLine());

                        Student newStudent = new Student(name, age, grade);
                        students.Add(nextId, newStudent);
                        Console.WriteLine($"Студент добавлен с ID = {nextId}");
                        nextId++;
                        break;
                    case "2": 
                        Console.Write("Введите ID: ");
                        if (int.TryParse(Console.ReadLine(), out int searchId))
                        {
                            if (students.ContainsKey(searchId))
                            {
                                Student s = students[searchId];
                                Console.WriteLine($"ID: {searchId}");
                                Console.WriteLine(s);
                            }
                            else
                            {
                                Console.WriteLine("Студент с таким ID не найден.");
                            }
                        }
                        break;

                    case "3": 
                        Console.Write("Введите ID для удаления: ");
                        if (int.TryParse(Console.ReadLine(), out int removeId))
                        {
                            if (students.Remove(removeId))
                                Console.WriteLine($"Студент с ID = {removeId} удалён.");
                            else
                                Console.WriteLine("Студент с таким ID не найден.");
                        }
                        break;

                    case "4": 
                        if (students.Count == 0)
                        {
                            Console.WriteLine("Список пуст.");
                        }
                        else
                        {
                            Console.WriteLine($"{"ID",-5} {"Имя",-15} {"Возраст",-8} {"Ср. балл"}");
                            Console.WriteLine(new string('-', 45));
                            foreach (KeyValuePair<int, Student> kvp in students)
                            {
                                Console.WriteLine($"{kvp.Key,-5} {kvp.Value.Name,-15}" +
                                                  $" {kvp.Value.Age,-8} {kvp.Value.AverageGrade}");
                            }
                        }
                        break;

                    case "5": 
                        isRunning = false;
                        break;

                    default:
                        Console.WriteLine("Неверный выбор.");
                        break;
                }
            }
        

    

  
