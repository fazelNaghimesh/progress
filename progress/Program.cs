
Console.ForegroundColor=ConsoleColor.Cyan;
Console.WriteLine("=====================================");
Console.WriteLine("    MY LEARNING PROGRESS - APARAT    ");
Console.WriteLine("=====================================");
Console.ResetColor();
Console.WriteLine();

List<string> topics = new List<string>()
{
    "1. Installation of VS 2022",
    "2. Syntax",
    "3. Array",
    "4. Loops",
    "5. project:Loops",
    "6. project:try - catch",
    "7. project:List + send to Get",
    "8. Fields and Properties",
    "9. Class - Object - Construcrot",
    "10. Part 1 : 'this' keyword",
    "    -> Resolving Ambiguity - Method Calling - Constructor Chaining",
    "11. Part2 :'this' keyword",
    "    ->Method Chaining",
    "12. Part3 : 'this' keyword",
    "    ->Indexer",
    "13.Dictionary + Project,

};

foreach(string topic in topics)
{
    if(topic.StartsWith(" "))
    {
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.Write("[OK]");
        Console.WriteLine(topic);
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Thread.Sleep(700);
        Console.Write("[OK] ");
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(topic);
    }
}

Console.WriteLine();
Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("---------------------------------------------------------");
Console.WriteLine(" Keep going! You are doing great. (Next: Advanced oop)   ");
Console.WriteLine("---------------------------------------------------------");
Console.ResetColor();

Console.WriteLine("\nPress any key to exit . . .");
Console.ReadKey();
