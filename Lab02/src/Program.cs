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

public sealed class PrototypeMarker : ICloneable
{
    public string Id { get; } public string Name { get; } public string Icon { get; }
    public PrototypeMarker(string id, string name, string icon) { Id=id; Name=name; Icon=icon; }
    public object Clone() => new PrototypeMarker(Guid.NewGuid().ToString("N"), Name, Icon);
}
public interface IMapThemeFactory { string CreateBackground(); string CreateLabelStyle(); PrototypeMarker CreateDefaultMarker(); }
public sealed class LightMapFactory : IMapThemeFactory { public string CreateBackground()=>"светлый"; public string CreateLabelStyle()=>"тёмный текст"; public PrototypeMarker CreateDefaultMarker()=>new("light-1","Точка карты","blue-pin"); }
public sealed class DarkMapFactory : IMapThemeFactory { public string CreateBackground()=>"тёмный"; public string CreateLabelStyle()=>"светлый текст"; public PrototypeMarker CreateDefaultMarker()=>new("dark-1","Точка карты","cyan-pin"); }
public static class Program
{
    public static void Main() {
        Console.WriteLine("ЛР 2. Abstract Factory + Prototype");
        IMapThemeFactory factory = new DarkMapFactory();
        var marker = factory.CreateDefaultMarker(); var copy = (PrototypeMarker)marker.Clone();
        Console.WriteLine($"Тема: {factory.CreateBackground()}, подписи: {factory.CreateLabelStyle()}");
        Console.WriteLine($"Исходный маркер: {marker.Id}/{marker.Icon}; копия: {copy.Id}/{copy.Icon}");
    }
}
