using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

public sealed record MapMarker(string Id, string Name, double Latitude, double Longitude, string Category = "Объект");
public static class MapData
{
    public static readonly List<MapMarker> Sample = new()
    {
        new("m1", "Главный корпус СКФУ", 45.0448, 41.9690, "Университет"),
        new("m2", "Парк Победы", 45.0428, 41.9731, "Парк"),
        new("m3", "Крепостная гора", 45.0445, 41.9680, "Достопримечательность")
    };
}

public sealed class MapRoute
{
    public string Name { get; init; } = "";
    public IReadOnlyList<MapMarker> Stops { get; init; } = Array.Empty<MapMarker>();
    public string Color { get; init; } = "blue";
    public void Print() { Console.WriteLine($"Маршрут: {Name}; цвет: {Color}"); foreach (var p in Stops) Console.WriteLine($" - {p.Name} ({p.Latitude:F4}, {p.Longitude:F4})"); }
}
public sealed class MapRouteBuilder
{
    private string _name = "Новый маршрут"; private readonly List<MapMarker> _stops = new(); private string _color = "blue";
    public MapRouteBuilder SetName(string name) { _name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Название обязательно") : name; return this; }
    public MapRouteBuilder AddStop(MapMarker marker) { _stops.Add(marker); return this; }
    public MapRouteBuilder SetColor(string color) { _color = color; return this; }
    public MapRoute Build() { if (_stops.Count < 2) throw new InvalidOperationException("Маршрут должен содержать минимум две точки."); return new MapRoute { Name = _name, Stops = _stops.ToArray(), Color = _color }; }
}
public static class Program
{
    public static void Main() {
        Console.WriteLine("ЛР 1. Интерактивная карта — Builder");
        var route = new MapRouteBuilder().SetName("Центр города").SetColor("green").AddStop(MapData.Sample[0]).AddStop(MapData.Sample[1]).AddStop(MapData.Sample[2]).Build();
        route.Print();
    }
}
