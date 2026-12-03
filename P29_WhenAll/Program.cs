using System.Diagnostics;

var sw=Stopwatch.StartNew();
await DownloadAsync("Report A", 1000);
await DownloadAsync("Report B", 1000);
await DownloadAsync("Report C", 1000);
Console.WriteLine($"Total time Ek ke baad Ek: {sw.ElapsedMilliseconds} ms");
sw.Restart();
await Task.WhenAll(
    DownloadAsync("Report A", 1000),
    DownloadAsync("Report B", 1000),
    DownloadAsync("Report C", 1000)
);
Console.WriteLine($"Total time Ek saath: {sw.ElapsedMilliseconds} ms");
int[] sizes=await Task.WhenAll(GetSizeAsync("aa.pdf"),GetSizeAsync("bbb.pdf"),GetSizeAsync("cccc.pdf"));
Console.WriteLine($"Total size: { string.Join(", ", sizes) } KB");


static async Task DownloadAsync(string name, int ms)
{
    await Task.Delay(ms);
    Console.WriteLine($"{name} done");
}

static async Task<int> GetSizeAsync(string file)
{
    await Task.Delay(300);
    return file.Length*100;
}