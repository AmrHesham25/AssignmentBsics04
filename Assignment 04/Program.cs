using System;

namespace Assignment_04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01

            //Console.Write("Enter a Number: ");
            //bool flage = int.TryParse(Console.ReadLine(), out int num);
            //while (!flage)
            //{
            //    Console.WriteLine("You must enter a number");
            //    flage = int.TryParse(Console.ReadLine(), out num);
            //}
            //for(int i = 1; i <= num ; i++)
            //{
            //    Console.Write(i + ",");
            //}
            #endregion

            #region Q02
            //Console.Write("Enter a Number: ");
            //bool flage01 = int.TryParse(Console.ReadLine(), out int num01);
            //while (!flage01)
            //{
            //    Console.WriteLine("You must enter a number");
            //    flage01 = int.TryParse(Console.ReadLine(), out num01);
            //}
            //for (int i = 1; i <= 12; i++)
            //{
            //    Console.Write(i*num01 + " ");
            //}
            #endregion

            #region Q03
            //Console.Write("Enter a Number: ");
            //bool flage02 = int.TryParse(Console.ReadLine(), out int num02);
            //while (!flage02)
            //{
            //    Console.WriteLine("You must enter a number");
            //    flage02 = int.TryParse(Console.ReadLine(), out num02);
            //}
            //for (int i = 1; i <= num02; i++)
            //{
            //    if (i%2==0)
            //    {
            //        Console.Write(i + " ");

            //    }
            //}
            #endregion

            #region Q04
            //Console.Write("Enter a First Number: ");
            //bool flage03 = int.TryParse(Console.ReadLine(), out int num03);
            //while (!flage03)
            //{
            //    Console.WriteLine("You must enter a number");
            //    flage03 = int.TryParse(Console.ReadLine(), out num03);
            //}
            //Console.Write("Enter a Second Number: ");
            //bool flage04 = int.TryParse(Console.ReadLine(), out int num04);
            //while (!flage04)
            //{
            //    Console.WriteLine("You must enter a number");
            //    flage04 = int.TryParse(Console.ReadLine(), out num04);
            //}
            //Console.Write(Math.Pow(num03, num04));

            #endregion

            #region Q05
            //int[] marks = new int[5];
            //int total = 0;

            //Console.WriteLine("Enter marks of five subjects: ");
            //for (int i =0; i<5; i++) 
            //{
            //    Console.Write($"Subject{i+1}: " );
            //    bool flage05 = int.TryParse(Console.ReadLine(), out int mark);
            //    while (!flage05)
            //    {
            //        Console.WriteLine("You must enter a number");
            //        flage05 = int.TryParse(Console.ReadLine(), out mark);
            //    }
            //    marks[i] = mark;
            //    total += mark;
            //}

            //double average = total / 5;
            //double percentage = (total / 500) * 100;

            //Console.WriteLine($"Total Marks = {total}" );
            //Console.WriteLine($"Average Marks = {average}" );
            //Console.WriteLine($"Percentage = {percentage}" );
            #endregion

            #region Q06
            //bool isValid;
            //int month;
            //do 
            //{
            //    Console.Write("Enter a Number Of Month 1:12: ");
            //    isValid = int.TryParse(Console.ReadLine(), out month);

            //}
            //while (!isValid || month >= 13);

            //if (month == 1 || month == 3 || month == 5 || month == 7 || month == 8 || month == 10 || month == 12)
            //{
            //    Console.WriteLine("Days in Month: 31");
            //}
            //else if (month == 2)
            //{
            //    Console.WriteLine("Days in Month: 28 || 29");
            //}
            //else
            //{
            //    Console.WriteLine("Days in Month: 30");
            //}
            #endregion

            #region Q07
            //double num1, num2, result = 0;
            //string operation;

            //Console.WriteLine("Simple Calculator");

            //Console.Write("Enter the first number: ");
            //while (!double.TryParse(Console.ReadLine(), out num1))
            //{
            //    Console.Write("Invalid input. Please enter a valid number: ");
            //}

            //Console.Write("Enter an operator (+, -, *, /): ");
            //operation = Console.ReadLine();

            //Console.Write("Enter the second number: ");
            //while (!double.TryParse(Console.ReadLine(), out num2))
            //{
            //    Console.Write("Invalid input. Please enter a valid number: ");
            //}

            //switch (operation)
            //{
            //    case "+":
            //        result = num1 + num2;
            //        Console.WriteLine($"Result: {num1} + {num2} = {result}");
            //        break;

            //    case "-":
            //        result = num1 - num2;
            //        Console.WriteLine($"Result: {num1} - {num2} = {result}");
            //        break;

            //    case "*":
            //        result = num1 * num2;
            //        Console.WriteLine($"Result: {num1} * {num2} = {result}");
            //        break;

            //    case "/":
            //        if (num2 != 0)
            //        {
            //            result = num1 / num2;
            //            Console.WriteLine($"Result: {num1} / {num2} = {result}");
            //        }
            //        else
            //        {
            //            Console.WriteLine("Error: Division by zero is not allowed.");
            //        }
            //        break;

            //    default:
            //        Console.WriteLine("Invalid operator. Please use +, -, *, or /.");
            //        break;
            //        }
            #endregion

            #region Q08

            //Console.Write("Enter a string: ");
            //string? input = Console.ReadLine();

            //if (string.IsNullOrEmpty(input))
            //{
            //    Console.WriteLine("You didn't enter any text.");
            //}
            //else
            //{
            //    char[] charArray = input.ToCharArray();
            //    Array.Reverse(charArray);

            //    string reversed = new string(charArray);
            //    Console.WriteLine("Reversed string: " + reversed);
            //}
            #endregion

            #region Q09
            //Console.Write("Enter a number: ");
            //bool valid = int.TryParse(Console.ReadLine(), out int num);
            //while (!valid)
            //{
            //    Console.WriteLine("Enter a valid Number: ");
            //    valid = int.TryParse(Console.ReadLine(), out num);
            //}
            //bool isNegative = num < 0;

            //int absNum = Math.Abs(num);
            //int reversed = 0;

            //while (absNum > 0)
            //{ 
            //    int digit = absNum % 10;
            //    reversed = reversed * 10 + digit;
            //    absNum /= 10;
            //}

            //if (isNegative)
            //    reversed *= -1;

            //Console.WriteLine("Reversed number: " + reversed);


            #endregion

            #region Q10
            //    Console.Write("Input starting number of range: "); 
            //    bool valid01 = int.TryParse(Console.ReadLine(), out int num01);

            //    while(!valid01)
            //    {
            //        Console.Write("Enter a Valid number: ");
            //        valid01 = int.TryParse(Console.ReadLine(), out  num01);

            //    }

            //    Console.Write("Input starting number of range: ");
            //    bool valid02 = int.TryParse(Console.ReadLine(), out int num02);

            //    while (!valid02)
            //    {
            //        Console.Write("Enter a Valid number: ");
            //        valid02 = int.TryParse(Console.ReadLine(), out num02);

            //    }


            //    for (int i = num01; i <= num02; i++)
            //    {
            //     if (IsPrime(i))
            //        {
            //            Console.Write(i + " ");
            //        }


            //    Console.WriteLine();

            //static bool IsPrime(int num)
            //        {
            //            if (num <= 1) return false;

            //            for (int i = 2; i <= Math.Sqrt(num); i++)
            //            {
            //                if (num % i == 0)
            //                    return false;
            //            }

            //            return true;
            //        }
            //    }
            #endregion

            #region Q11
            //Console.Write("Enter the time taken to complete the task (in hours): ");
            //bool validInput = double.TryParse(Console.ReadLine(), out double time);

            //while (!validInput || time <= 0)
            //{
            //    Console.Write("Invalid input. Please enter a valid positive number: ");
            //    validInput = double.TryParse(Console.ReadLine(), out time);
            //}

            //Console.WriteLine(); 

            //if (time >= 2 && time < 3)
            //{
            //    Console.WriteLine("Highly efficient");
            //}
            //else if (time >= 3 && time < 4)
            //{
            //    Console.WriteLine("You need to improve your speed");
            //}
            //else if (time >= 4 && time < 5)
            //{
            //    Console.WriteLine("You need training to improve your speed");
            //}
            //else if (time >= 5)
            //{
            //    Console.WriteLine("You are to leave the company");
            //}
            //else
            //{
            //    Console.WriteLine("Time is too short to evaluate efficiency");
            //}

            #endregion
        }
    }
}
