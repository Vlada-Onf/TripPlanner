using System.Text.Json;

string json = File.ReadAllText("data/lviv_raw.json");
var options = new JsonSerializerOptions {PropertyNameCaseInsensitive =  true};
OsmResponse? data = JsonSerializer.Deserialize<OsmResponse>(json, options);
if (data == null)
{
    Console.WriteLine("Не вдалося прочитати дані");
    return;
}
Console.WriteLine($"Всього місць: {data.Elements.Count}");

int withOpeningHours = data.Elements.Count (e => e.Tags.ContainsKey("opening_hours"));
Console.WriteLine($"Місця з годинами роботи: {withOpeningHours}");

int withFee = data.Elements.Count(e => e.Tags.ContainsKey("fee"));
Console.WriteLine($"Вказано чи платний вхід: {withFee}");

int withName = data.Elements.Count(e => e.Tags.ContainsKey("name"));
Console.WriteLine($"Вказано імʼя: {withName}");

Console.WriteLine("Типи: ");
foreach (var group in data.Elements.GroupBy(e => e.Type))
{
    Console.WriteLine($"{group.Key}: {group.Count()}");
}

Console.WriteLine("Туристичні місця: "); 
foreach (var group in data.Elements
             .Where(e => e.Tags.ContainsKey("tourism"))
             .GroupBy(e => e.Tags["tourism"])) 
{ 
    Console.WriteLine($"{group.Key}: {group.Count()}");
}

Console.WriteLine("Історичні місця: ");
foreach (var group in data.Elements
             .Where(e => e.Tags.ContainsKey("historic"))
             .GroupBy(e => e.Tags["historic"]))
{
    Console.WriteLine($"{group.Key}: {group.Count()}");
}
    
public class OsmResponse
{
    public List<OsmElement> Elements { get; set; } = new();
}

public class OsmElement
{
    public long Id { get; set; }
    public string Type { get; set; } = "";
    public double? Lat { get; set; }
    public double? Lon { get; set; }
    public Dictionary<string, string> Tags { get; set; } = new();
}

