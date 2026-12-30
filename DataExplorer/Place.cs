namespace DataExplorer;

public class Place
{
    public long Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public string Category { get; set; } = "";
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    //private string _location;
    public int? VisitMinutes { get; set; }
    public string City { get; set; } = "";
    public decimal? Price { get; set; }
    public string? OpeningHours { get; set; }
}