// using AI_Exercises;
//
// Person dim = new ();
// Person kosa = new ("Kosa");
// Person tolya = new("Tolya", 32);
//
// GameItem item1 = new GameItem();
// GameItem item2 = new GameItem("Sword");
// GameItem item3 = new GameItem("Sword", "Cockslayer", 5);


// Theme 1

// L1

// Console.WriteLine("I'm learning C#");

// L2
// Console.WriteLine("Language: C#");
// Console.WriteLine("Platform .NET");

// L3
// Console.WriteLine("Hello world!" + "\nC# работает на .NET и поддерживает Windows, Linux и MacOS.");


// Theme 5

// L1
// string name = "Dim";
// int age = 30;
// Console.WriteLine($"My name is {name}, I am {age} y.o.");
//
// L2
// string city = "SPB";
// string hobby = "games";
// int years = 15;
// Console.WriteLine($"My city is {city}, I am {hobby}. And I am doing it for {years} years!");

// L3
// Console.WriteLine("Enter your name:");
// string name = Console.ReadLine();
// Console.WriteLine("Enter your age:");
// int age = Convert.ToInt32(Console.ReadLine());
//
// Console.WriteLine($"Hello {name}! You are {age} years old.");


// Theme 7

// L1

// Console.WriteLine("Enter base of the triangle:");
// float baseTriangle = float.Parse(Console.ReadLine());
// Console.WriteLine("Enter height of the triangle:");
// float heightTriangle = float.Parse(Console.ReadLine());
//
// float squareTriangle = (baseTriangle * heightTriangle) / 2;
//
// Console.WriteLine($"Square of the triangle is: {squareTriangle}");


// L2

// Console.WriteLine("Enter your XP amount:");
// int xpAmount = int.Parse(Console.ReadLine());
//
// int level = xpAmount >= 1000 ? 2 : 1;
//
// Console.WriteLine($"XP: {xpAmount}. Level: {level}");


// L3

// while (true)
// {
//     Console.WriteLine("Enter any number:");
//     int num = int.Parse(Console.ReadLine());
//
//     string result = num switch
//     {
//         int n when (n % 3 == 0 && n % 5 == 0) => "Awesome",
//         int n when (n % 3 == 0) => "Perfect",
//         int n when (n % 5 == 0) => "Good",
//         _ => "Bad"
//     };
// }

// L4

// int rnd = new Random().Next(1, 100);
// Console.WriteLine($"Number: {rnd}");
// Console.WriteLine($"Square: {Math.Pow(rnd, 2)}");
// Console.WriteLine($"Square root: {Math.Sqrt(rnd)}");

// L5

// Console.WriteLine("Enter X coordinate of the shot:");
// float inputX = Convert.ToSingle(Console.ReadLine());
// Console.WriteLine("Enter Y coordinate of the shot:");
// float inputY = Convert.ToSingle(Console.ReadLine());
//
// double distance = Math.Sqrt(inputX * inputX + inputY * inputY);
//
// string result = distance switch
// {
//      <= 1 => "Huge balls!",
//      <= 3 => "Not bad..",
//     _ => "You fool, nigga!"
// };
//
// Console.WriteLine(result);


// Theme 8

// L1

Console.WriteLine("Enter a number:");
int input = int.Parse(Console.ReadLine());

Console.ForegroundColor = input switch
{
    > 0 => ConsoleColor.Green,
    < 0 => ConsoleColor.Red,
    _   => ConsoleColor.Yellow
};

Console.WriteLine(input > 0 ? "Positive" : input < 0 ? "Negative" : "Zero");
Console.ResetColor();