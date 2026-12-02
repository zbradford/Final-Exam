
using System.Collections.Concurrent;
using System.Formats.Asn1;
using System.Globalization;

Question1();
Question2();
Question3();
Question4();
Question5();
Question6();
Question7();
Question8();
Question9();
/*Question10();*/
Question11();

static void Question1()
{
    Console.WriteLine("Welcome to CSCI 1250!");
    Console.WriteLine("My motto is \"Practice makes progress\"");
    Console.WriteLine("Time to write some code.");
}

static void Question2()
{
    string itemName = "Notebook";
    int quantity = 3;
    double price = 2.49;
    bool inStock = true;

    Console.WriteLine("Item: " + itemName);
    Console.WriteLine("Quantity: " + quantity);
    Console.WriteLine("Price: " + price);
    Console.WriteLine("In stock: " + inStock);
}

static void Question3()
{
    Console.Write("What is your name? ");
    string name = Console.ReadLine();
    Console.Write("How old are you? ");
    int age = Convert.ToInt32(Console.ReadLine());
    int ageNextYear = age + 1;
    Console.WriteLine("Hello, " + name + "! Next year you will be " + ageNextYear + ".");
}
static void Question4()
{
    Console.Write("First whole number: ");
    int numOne = Convert.ToInt32(Console.ReadLine());
    Console.Write("Second whole number: ");
    int numTwo = Convert.ToInt32(Console.ReadLine());
    int add = numOne + numTwo;
    int sub = numOne - numTwo;
    int mul = numOne * numTwo;
    int dev = numOne / numTwo;
    int rem = numOne % numTwo;
    Console.WriteLine(numOne + " + " + numTwo + " = " + add);
    Console.WriteLine(numOne + " - " + numTwo + " = " + sub);
    Console.WriteLine(numOne + " * " + numTwo + " = " + mul);
    Console.WriteLine(numOne + " / " + numTwo + " = " + dev);
    Console.WriteLine(numOne + " % " + numTwo + " = " + rem);

}

static void Question5()
{
    Console.Write("Radius of the circle: ");
    int radius = Convert.ToInt32(Console.ReadLine());
    
    double area = Math.PI * Math.Pow(radius, 2);
    area = Math.Round(area, 2);
    Console.WriteLine("Area: " + area);
}
static void Question6()
{
    Console.Write("Enter your score: ");
    int score = Convert.ToInt32(Console.ReadLine());

    if(score >= 90)
    {
        Console.WriteLine("Your grade is A.");
    }
    else if(score >= 80)
    {
        Console.WriteLine("Your grade is B.");
    }
    else if(score >= 70)
    {
        Console.WriteLine("Your grade is C.");
    }
    else if(score >= 60)
    {
        Console.WriteLine("Your grade is D.");
    }
    else
    {
        Console.WriteLine("Your grade is F.");
    }
}
static void Question7()
{
    Console.Write("Enter your age: ");
    int age = Convert.ToInt32(Console.ReadLine());

    if(age >= 13 && age <= 19)
    {
        Console.WriteLine("You are a teenager.");
    }
    else
    {
        Console.WriteLine("You are not a teenager.");
    }
    if(age <= 12 || age >= 65)
    {
        Console.WriteLine("You get the discount price.");
    }
    else
    {
        Console.WriteLine("You pay the regular ticket price.");
    }
}
static void Question8()
{
    Console.Write("Enter the magic word: ");
    string word = Console.ReadLine();
    int attempts = 1;
    while(word != "please")
    {
        Console.Write("Try again: ");
        word = Console.ReadLine();
        attempts++;
    }
    Console.WriteLine("Correct! It took you " + attempts + " attempts.");
}
static void Question9()
{
    Console.Write("Enter a positive whole number: ");
    int number = Convert.ToInt32(Console.ReadLine());
    int total = 0;
    for(int i = 1; i<=number; i++)
    {
       total = total + i;
    }
    Console.WriteLine("The sum of the numbers from 1 to " + number + " is " + total + ".");
}
static void Question10()
{
    string answer = "y";
    bool y = true;
    bool n = false;
    do
    {
    Console.Write("Enter a number: ");
    double number = Convert.ToDouble(Console.ReadLine());
    double doubled = Math.Pow(number, 2);
    Console.WriteLine(number + " doubled is " + doubled + ".");
    Console.Write("Go again? (y/n): ");
    answer = Console.ReadLine();
    bool cont = Convert.ToBoolean(answer);
    }while(y);
    Console.WriteLine("Goodbye!");
}
static void Question11()
{
    Console.Write("How many rows? ");
    int rows = Convert.ToInt32(Console.ReadLine());
    for(int i = 1; i <= rows; i++)
    {
        Console.WriteLine("");
        int x = 0;
        while(x < i)
        {
            Console.Write("*");
            x++;
        }
    }
}