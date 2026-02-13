using System.Globalization;

namespace Assigement05;

enum Dayofweek
{
    saturday=1,
    sunday=2,
    monday=3,
    tuesday=4,
    wednesday=5,
    thursday=6,
    friday=7
}

enum Grade
{
    A,
    B,
    C,
    D,
    F
    
}


class Program
{
    public static double Add(double num1, double num2)
    {
        return num1 + num2;
    }

    public static double Subtract(double num1, double num2)
    {
        return num1 - num2;
    }

    public static double Multiply(double num1, double num2)
    {
        return num1 * num2;
    }

    public static double Divide(double num1, double num2)
    {
        try
        {
          
                return num1 / num2;
           

        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
        return num1 / num2;
    }

    public static void CalculateCircle(double radius, out double area, out double circumference)
    {
        area=Math.PI*radius*radius;
        circumference=2*Math.PI*radius;
    }

   
    static void Main(string[] args)
    {
        //question1
            Console.WriteLine("Enter a day Number (1-7):");
            int day = int.Parse(Console.ReadLine());
            Dayofweek dayofweek = (Dayofweek)day;
            Console.WriteLine($"Day of week: {dayofweek}");
            switch (dayofweek)
            {
                case Dayofweek.saturday:
                    Console.WriteLine("It 's a holiday");
                    break;
                case Dayofweek.sunday:
                    Console.WriteLine("It 's a holiday");
                    break;
                case Dayofweek.monday:
                    Console.WriteLine("It 's a worday");
                    break;
                case Dayofweek.tuesday:
                    Console.WriteLine("It 's a workday");
                    break;
                case Dayofweek.wednesday:
                    Console.WriteLine("It 's a workday");   
                    break;
                case Dayofweek.thursday:
                    Console.WriteLine("It 's a workday");
                    break;
                case Dayofweek.friday:
                    Console.WriteLine("It 's a workday");
                    break;
                default:
                    Console.WriteLine("sorry, you wrote a wrong number ");
                    break;
                
                
            }
        // question2 
        int sum = 0;
        int count = 0;
        double average = 0;
        
        Console.WriteLine("enter size of array :");
        int size =int.Parse(Console.ReadLine());
        int [] numbers = new int[size];
        for (int i = 0; i < size; i++)
        {
            Console.WriteLine($"enter element [{i}]:");
            numbers[i] = int.Parse(Console.ReadLine());
            
        }

        for (int i = 0; i < numbers.Length; i++)
        {
            sum+=numbers[i];
            count++;
        }
        Console.WriteLine($"the sum of array is {sum}");
        average = sum / count;
        Console.WriteLine($"The average is {average}");
        int max = numbers[0], min=numbers[0];
        for (int i = 0; i < numbers.Length; i++)
        {
            if (numbers[i] > max)
                max = numbers[i];
        }

        for (int i = 0; i < numbers.Length; i++)
        {
            if (numbers[i] < min)
                min = numbers[i];
        }
        Console.WriteLine($"The max is {max}");
        Console.WriteLine($"The min is {min}");
        // print array reverse
      Console.WriteLine("Reverse=:");

        for (int i = numbers.Length-1; i >=0; i--)
        {
            
            
            Console.WriteLine($"{numbers[i]} , ");
        }
        //question 3
        int students = 3;
        int subjects = 4;
        double[,] grades = new double[students, subjects];

        // Read grades from user
        for (int i = 0; i < students; i++)
        {
            Console.WriteLine($"Enter grades for Student {i + 1}:");
            for (int j = 0; j < subjects; j++)
            {
                Console.Write($"  Subject {j + 1}: ");
                // Validate input
                while (!double.TryParse(Console.ReadLine(), out grades[i, j]) || grades[i, j] < 0 || grades[i, j] > 100)
                {
                    Console.Write("  Invalid input. Enter a grade between 0 and 100: ");
                }
            }
        }

        double totalSum = 0;

        // Calculate and print each student's average
        for (int i = 0; i < students; i++)
        {
            double studentSum = 0;
            for (int j = 0; j < subjects; j++)
            {
                studentSum += grades[i, j];
            }
            double studentAverage = studentSum / subjects;
            Console.WriteLine($"Average for Student {i + 1}: {studentAverage:F2}");
            totalSum += studentSum;
        }

        // Calculate and print overall class average
        double classAverage = totalSum / (students * subjects);
        Console.WriteLine($"Overall class average: {classAverage:F2}");
        // question 4 
        Console.WriteLine("please enter two numbers :");
        int number1 = int.Parse(Console.ReadLine());
        int number2 = int.Parse(Console.ReadLine());
        Console.WriteLine("enter a op:");
        char op = char.Parse(Console.ReadLine());
        double result=default;
        if (op == '+')
        {
            result = Add(number1, number2);
            Console.WriteLine($"the sum of two numbers : {number1}+{number2}={result}");
        }
        else if (op == '-')
        {
            result = Subtract(number1, number2);
            Console.WriteLine($"the substract of two numbers : {number1}-{number2}={result}");
            
        }
        else if (op == '*')
        {
            result = Multiply(number1, number2);
            Console.WriteLine($"the multiplication of two numbers : {number1}*{number2}={result}");
        }
        else
        {
            result = Divide(number1, number2);
            Console.WriteLine($"the division of two numbers : {number1}/{number2}={result}");
        }
        // question 5
        CalculateCircle(3,out var area,out var circumference);
        Console.WriteLine($"The area is {area} and the circumference is {circumference}");
        // mini-console-application
        int[] ScoreStudensts = new int[5];
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine($"enter score of student {i+1}: ");
            ScoreStudensts[i] = int.Parse(Console.ReadLine());
        }

        for (int i = 0; i < ScoreStudensts.Length; i++)
        {
            Grade grade = GetGrade(ScoreStudensts[i]);
            Console.WriteLine($"Student{i+1}: Score={ScoreStudensts[i]}-> Grade={grade}");
        }

        double averagestudents = CalculateAverage(ScoreStudensts);
        Console.WriteLine($"the average of score students :{averagestudents}");
        GetMinMax(ScoreStudensts,out int maxScores,out int minScores);
        Console.WriteLine($"the min of scores -> {minScores} and max of scores -> {maxScores}");
        




    }

    public static Grade GetGrade(int Score)
    {
        if(Score>=90)
            return Grade.A;
        else if(Score>=80)
            return Grade.B;
        else if (Score >= 70)
            return Grade.C;
        else if(Score >= 60)
            return Grade.D;
        else
            return  Grade.F;
                
    }

    public static double CalculateAverage(int[] ScoreStudets)
    {
        double sum = 0,count =0;
        for (int i = 0; i < ScoreStudets.Length; i++)
        {
            sum+=ScoreStudets[i];
            count++;

        }
        double average = sum / count;
        return average;
    }

    public static void GetMinMax(int[] ScoresStudens, out int Max, out int Min)
    {
        int min = ScoresStudens[0], max = ScoresStudens[0];
        for (int i = 0; i < ScoresStudens.Length; i++)
        {
            if (ScoresStudens[i] < min)
                min = ScoresStudens[i];
        }

        for (int i = 0; i < ScoresStudens.Length; i++)
        {
            if (ScoresStudens[i] > max)
                max = ScoresStudens[i];
        }
        Max = max;
        Min = min;  
            
                
    }
}