#:property TargetFramework=net10.0

Console.WriteLine($"Current directory: {Environment.CurrentDirectory}");
Console.WriteLine(new string('-', 40));
Console.WriteLine($"File path: {AppContext.GetData("EntryPointFilePath")}");
Console.WriteLine(new string('-', 40));
Console.WriteLine($"Base directory: {AppContext.BaseDirectory}");
