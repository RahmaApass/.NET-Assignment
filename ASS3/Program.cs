using System;
using System.ComponentModel;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ASS3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //Write a program that allows the user to enter a number then print it.
            //***************************************************
            //Console.WriteLine("Please, Enter a Number")
            //int number;
            //int.TryParse(Console.ReadLine() ?? "0", out number);
            //Console.Clear();
            //Console.WriteLine($"Your number is {number}");
            #endregion
            #region Q2
            //Write C# program that converts a string to an integer,
            //but the string contains non-numeric characters. And mention what will happen
            //**************************************************
            //String name = "Rahma";
            //int num1=int.Parse(name);// will throw exeption
            //int num2 = (int)name; // it give me an error befror run -> Cannot convert type 'string' to 'int'
            #endregion
            #region Q3
            //Write C# program that Perform a simple arithmetic operation with floating-point numbers
            //***************************************************

            //float x =1.25f,y=2.2f ;
            //Console.WriteLine($"x + y = {x + y}");
            //Console.WriteLine($"x - y = {x - y}");
            //Console.WriteLine($"x * y = {x * y}");
            //Console.WriteLine($"x / y = {x / y}");
            #endregion
            #region Q4
            //Write C# program that Extract a substring from a given string.
            //***************************************************
            //Console.Write("Enter your string : ");
            //String? str =Console.ReadLine();

            //int start, numOfChar;
            //Console.Write("Enter Start : ");
            //int.TryParse(Console.ReadLine()??"0",out start);

            //Console.Write("Enter Number of Characters : ");
            //int.TryParse(Console.ReadLine() ?? "0", out numOfChar);

            //String newStr = str.Substring(start, numOfChar);
            //Console.Write($" your Sub String is : {newStr}");
            #endregion
            #region Q5
            //Write C# program that Assigning one value type variable to another
            //and modifying the value of one variable and mention what will happen
            //***************************************************

            //int x = 10;
            //int y = x;
            //Console.WriteLine(x);//10
            //Console.WriteLine(y);//10
            //x += 10;
            //Console.WriteLine(x);//20
            //Console.WriteLine(y);//10
            //As int is a value type so it store in stack by it is value not a reference so at assigning it was just taking a copy from value x


            #endregion
            #region Q6
            //Write C# program that Assigning one reference type variable to anothe
            //and modifying the object through one variable and mention what will happen
            //***************************************************
            // Line l1 = new Line();
            // Console.WriteLine(l1.x);//0
            //Line l2 = l1;
            //Console.WriteLine(l2.x);//0
            //l2.x=7; 
            //Console.WriteLine(l1.x);//7
            //Console.WriteLine(l2.x);//7
            //CLR allocate 4 byte in stack for a pointer that that indicates to the instance in heap
            //and when assign l1 to l2 it CLR will alocate also 4byte to pointer l2 that also indicates to the same instance
            //then any modifcation by l1,l2 will affect the same instance
            #endregion
            #region Q7
            //Write C# program that take two string variables and print them as one variable
            //***************************************************
            //Console.Write("Enter first string : ");
            //String str1 = Console.ReadLine();

            //Console.Write("Enter Second string : ");
            //String str2 =Console.ReadLine();

            //String str3 =  str1 + str2;
            //Console.WriteLine($"Your complete string is {str3}");

            #endregion
            #region Q8
            //Write a program that calculates the simple interest given the principal amount, rate of interest, and time.
            //The formula for simple interest is Interest = (principal * rate * time) / 100.
            //***************************************************

            //Console.WriteLine("calculates the simple interest !!");
            //Console.Write("Enter principal : ");
            //double.TryParse(Console.ReadLine(), out double principal);

            //Console.Write("Enter rate : ");
            //double.TryParse(Console.ReadLine(), out double rate);

            //Console.Write("Enter time : ");
            //double.TryParse(Console.ReadLine(), out double time);

            //double result = (principal * rate * time) / 100;
            //Console.WriteLine($"interest is {result}%");

            #endregion
            #region Q9
            //Write a program that calculates the Body Mass Index (BMI) given a person's weight in kilograms and height in meters.
            //The formula for BMI is BMI = (Weight) / (Height * Height)
            //***************************************************

            //Console.WriteLine("calculates the Body Mass Index (BMI) !!");
            //Console.Write("Enter weight in kilograms : ");
            //double.TryParse(Console.ReadLine(), out double weight);

            //Console.Write("Enter height in meters : ");
            //double.TryParse(Console.ReadLine(), out double height);

            //double BMI = weight / (height * height);

            //Console.WriteLine($"The BMI is {BMI} .");

            #endregion
            #region Q10
            //Write a program that uses the ternary operator to check if the temperature is too hot, too cold, or just good.
            //Assign the result in a variable then display the result.
            //Assume that below 10 degrees is "Just Cold", above 30 degrees is "Just Hot", and anything else is "Just Good".

            //***************************************************

            //Console.WriteLine("check if the temperature is too hot, too cold, or just good. !!");
            //Console.Write("Enter the temperature : ");
            //double.TryParse(Console.ReadLine(), out double temperature);
            //string result = (temperature > 30) ? "too hot" : (temperature < 10) ? "too cold" : "good";
            //Console.WriteLine(result);


            #endregion
            #region Q11
            //Write a program that takes the date from the user and displays it in various formats using string interpolation.
            //Ex:
            //Today’s date : 20 , 11 , 2001
            //Today's date : 20 / 11 / 2001
            //Today's date : 20 – 11 – 2001

            //***************************************************

            //Console.WriteLine("displays date in various formats");
            //Console.Write("Enter Day : ");
            //int.TryParse(Console.ReadLine(), out int Day);

            //Console.Write("Enter Month : ");
            //int.TryParse(Console.ReadLine(), out int month);

            //Console.Write("Enter Year : ");
            //string year=Console.ReadLine();

            //Console.WriteLine($"Today’s date : {Day} , {month} , {year} .");
            //Console.WriteLine($"Today’s date : {Day} / {month} / {year} .");
            //Console.WriteLine($"Today’s date : {Day} - {month} - {year} .");



            #endregion
            #region Q12
            // What is the output of the following C# code?
            //DateTime date = new DateTime(2024, 6, 14); Console.WriteLine($"The event is on {date:MM/dd/yyyy}");
            //The event is on 14/06/2024 
            //The event is on 2024-06-14
            //The event is on 06/14/2024 =>the answer
            //The event is on June 14, 2024
            #endregion
            #region Q13
            //Which of the following statements is correct about the C#.NET code snippet given below?
            //int d;
            //d = Convert.ToInt32(!(30 < 20));

            // A value 0 will be assigned to d.
            //A value 1 will be assigned to d. =>the answer
            //A value -1 will be assigned to d.
            //The code reports an error.
            //The code snippet will work correctly if ! is replaced by Not.
            #endregion
            #region Q14
            //hich of the following is the correct output for the C# code given below?
            //Console.WriteLine(13 / 2 + " " + 13 % 2);

            //6.5 1
            //6.5 0
            //6 0
            //6 1 =>the answer
            //6.5 6.5

            #endregion
            #region Q15
            //What will be the output of the C# code given below?

            int num = 1, z = 5;
            if (!(num <= 0))//true
                Console.WriteLine(++num + z++ + " " + ++z);// num+=1=2 +5=7, z++=6 ++z=7
            else
                Console.WriteLine(--num + z-- + " " + --z);

            //5 6
            //6 5
            //6 6
            //7 7 => answer

            #endregion
        }
    }
}
