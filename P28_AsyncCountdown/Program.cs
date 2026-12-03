Console.WriteLine($"Start: {System.DateTime.Now:HH:mm:ss}");
await CountdownAsync(3);
string msg=await GetgreetingAsync("Ravi");
Console.WriteLine(msg);
Console.WriteLine($"End: {System.DateTime.Now:HH:mm:ss}");



static async Task CountdownAsync(int from)
{
    for(int i=from;i>=1;i--)
    {
        Console.WriteLine($"  {i}...");
        await Task.Delay(1000);
    }
    Console.WriteLine("Go!");
}

static async Task<string> GetgreetingAsync(string name)
{
    await Task.Delay(500);
    return $"Namaste, {name}! (async method se aaya)";
}