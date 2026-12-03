using System.Runtime.CompilerServices;
using System.Text.Json;

List<Expense> expenses = [
    new Expense(new DateOnly(2024, 1, 1), "Food", 12.50m),
    new Expense(new DateOnly(2024, 1, 2), "Transport", 5.75m),
    new Expense(new DateOnly(2024, 1, 3), "Entertainment", 20.00m)
];

var options=new JsonSerializerOptions { WriteIndented = true };
string json=JsonSerializer.Serialize(expenses, options);
await File.WriteAllTextAsync("expenses.json", json);

Console.WriteLine($"Expenses {expenses.Count} saved to expenses.json");
Console.WriteLine(json);

string text=await File.ReadAllTextAsync("expenses.json");
List<Expense> loadedExpenses=JsonSerializer.Deserialize<List<Expense>>(text)??[];
Console.WriteLine($"Expenses {loadedExpenses.Count} | Total: ${loadedExpenses.Sum(e => e.Amount):N2} loaded from expenses.json");
Console.WriteLine($"Same data? {expenses.SequenceEqual(loadedExpenses)}");

record Expense(DateOnly Date, string Category, decimal Amount);