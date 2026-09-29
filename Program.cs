//1
//int n = 10;
//int[] massiv = new int[n];
//Random rnd = new Random();
//for (int i = 0; i < n; i++)
//{
  //  massiv[i] = rnd.Next(-10, 11);
//}
//int max = massiv[0];

//for (int i = 1; i < n; i++)
//{
  //  if (massiv[i] > max)
     //   max = massiv[i];
//}
//Console.WriteLine(max);
//2
//int N = 10;
//int A = 2;
//int D = 3;

//int[] massiv = new int[N];

//for (int i = 0; i < N; i++)
//{
//    massiv[i] = A + i * D;
//}

//for (int i = 0; i < N; i++)
//{
 //   Console.Write(massiv[i] + " ");
//}

//3
 //int N = 10;
 //int A = 2;
// int D = 3;
 //int[] massiv = new int[N];
 //int current = A; 
// for (int i = 0; i < N; i++)
 //{
  //   massiv[i] = current;
 //    current *= D; 
 //}
 //for (int i = 0; i < N; i++)
 //{
 //    Console.Write(massiv[i] + " ");
// }

//4
 //int N = 10;
 //int A = 1;
 //int B = 2;

 //int[] massiv = new int[N];

// massiv[0] = A;
 //massiv[1] = B;

 //int sum = A + B; 

 //for (int i = 2; i < N; i++)
 //{
    // massiv[i] = sum;
  //   sum += massiv[i]; 
// }

 //for (int i = 0; i < N; i++)
 //{
    // Console.Write(massiv[i] + " ");
 //}
 
 
 //5
 
 //int[,] massiv = new int[4, 4];
// Random rnd = new Random();
 //for (int i = 0; i < 4; i++)
 //{
  //   for (int j = 0; j < 4; j++)
   //  {
   //      massiv[i, j] = rnd.Next(-5, 6); 
   //  }
 //}
 //Console.WriteLine("Исходный массив:");
 //for (int i = 0; i < 4; i++)
 //{
    // for (int j = 0; j < 4; j++)
    // {
    //     Console.Write(massiv[i, j] + "\t");
  //   }
  //   Console.WriteLine();
 //}
 //int min = massiv[0, 0];
// for (int i = 0; i < 4; i++)
 //{
    // for (int j = 0; j < 4; j++)
    // {
     //    if (massiv[i, j] < min)
     //        min = massiv[i, j];
   //  }
 //}
 //Console.WriteLine("Минимальный элемент: " + min);


 //for (int i = 0; i < 4; i++)
// {
    // for (int j = 0; j < 4; j++)
   //  {
      //   if (massiv[i, j] % 2 == 0)
        //     massiv[i, j] *= 2;
     //    else
     //        massiv[i, j] *= 3;
    // }
 //}
 //Console.WriteLine("\nНовый массив:");
 //for (int i = 0; i < 4; i++)
 //{
    // for (int j = 0; j < 4; j++)
    // {
    //     Console.Write(massiv[i, j] + "\t");
  //   }
//Console.WriteLine();
// }
 //int minNew = massiv[0, 0];
 //for (int i = 0; i < 4; i++)
 //{
  //   for (int j = 0; j < 4; j++)
   //  {
     //    if (massiv[i, j] < minNew)
      //       minNew = massiv[i, j];
  //   }
// }
 //Console.WriteLine("Минимальный элемент нового массива: " + minNew);
 
 
 //6
 //Console.Write("Размер массива N = ");
 //int n = int.Parse(Console.ReadLine());

// int[] massiv = new int[n];
// Random rnd = new Random();
 //int sum = 0;

 //for (int i = 0; i < n; i++)
 //{
  //   massiv[i] = rnd.Next(-13, 12);
  //   sum += massiv[i];
// }


 //Console.Write("Массив: ");
 //for (int i = 0; i < n; i++)
 //{
   //  Console.Write(massiv[i] + " ");
 //}
 //Console.WriteLine();

 //Console.WriteLine("Сумма элементов: " + sum);
 

//7

//Console.Write("Размер массива N = ");
// int n = int.Parse(Console.ReadLine());

// int[] massiv = new int[n];
 //Random rnd = new Random();

// for (int i = 0; i < n; i++)
// {
 //    massiv[i] = rnd.Next(-19, 27);
// }
 
// Console.Write("Массив: ");
 //for (int i = 0; i < n; i++)
// {
   //  Console.Write(massiv[i] + " ");
// }
 //Console.WriteLine();

// long product = 1;

// for (int i = 1; i < n; i += 2)
 //{
  //   product *= massiv[i];
 //}

 //Console.WriteLine("Произведение элементов с нечётными номерами: " + product);
  
     //8
    // Console.Write("Размер массива N = ");
    // int n = int.Parse(Console.ReadLine());

     //int[] massiv = new int[n];
     //Random rnd = new Random();
     //int zeroCount = 0;

    // for (int i = 0; i < n; i++)
  //   {
//         massiv[i] = rnd.Next(-10, 11);
 //      if (massiv[i] == 0)
  //           zeroCount++;
 //    }


   //  Console.Write("Массив: ");
   //  for (int i = 0; i < n; i++)
   //  {
   //      Console.Write(massiv[i] + " ");
   //  }
   //  Console.WriteLine();

   //  Console.WriteLine("Количество нулей: " + zeroCount);
     
     //9
     Console.Write("Размер массива n = ");
     int n = int.Parse(Console.ReadLine());

     int[,] massiv = new int[n, n];
     Random rnd = new Random();
     for (int i = 0; i < n; i++)
     {
      for (int j = 0; j < n; j++)
      {
       massiv[i, j] = rnd.Next(-3, 4); 
      }
     }
     Console.WriteLine("Исходный массив:");
     for (int i = 0; i < n; i++)
     {
      for (int j = 0; j < n; j++)
      {
       Console.Write(massiv[i, j] + "\t");
      }
      Console.WriteLine();
     }
     double sumDiag = 0;

     for (int i = 0; i < n; i++)
     {
      sumDiag += massiv[i, i]; 
     }

     double avgDiag = sumDiag / n;
     Console.WriteLine("Среднее арифметическое главной диагонали: " + avgDiag);
     for (int i = 0; i < n; i++)
     {
      for (int j = 0; j < n; j++)
      {
       if (massiv[i, j] < 0)
       {
        massiv[i, j] = -massiv[i, j]; 
       }
      }
     }
     Console.WriteLine("\nНовый массив (отрицательные заменены на модуль):");
     for (int i = 0; i < n; i++)
     {
      for (int j = 0; j < n; j++)
      {
       Console.Write(massiv[i, j] + "\t");
      }
      Console.WriteLine();
     }


     double sumDiagNew = 0;

     for (int i = 0; i < n; i++)
     {
      sumDiagNew += massiv[i, i];
     }

     double avgDiagNew = sumDiagNew / n;
     Console.WriteLine("Среднее арифметическое главной диагонали нового массива: " + avgDiagNew);