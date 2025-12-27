string orderStream = "B123,C234,A345,C15,B177,G3003,C235,B179";
string[] orders = orderStream.Split(',');
Console.WriteLine("=== BEFORE SORT ===");
foreach (string order in orders)
{
    Console.WriteLine(order);
}
Array.Sort(orders);

Console.WriteLine($"\n=== AFTER SORT ===");
foreach (string order in orders)
{
    Console.WriteLine(order);
}
Console.WriteLine("\n=== FINAL OUTPUT ===");
foreach (string order in orders)
{
    if (order.Length != 4)
    {
        Console.WriteLine($"{order}\t- Error ");
    }
    else
        Console.WriteLine(order);
}