namespace test;

public class Student
{       public string Name { get; set; }
        public int Age { get; set; }
        public double AverageGrade { get; set; }

        public Student(string name, int age, double averageGrade)
        {
            Name = name;
            Age = age;
            AverageGrade = averageGrade;
        }

        public override string ToString()
        {
            return $"Имя: {Name}, Возраст: {Age}, Средний балл: {AverageGrade}";
        }
    }

 
         
           
    

