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

public sealed record ValidationResult(bool IsValid,string Message);
public abstract class MapValidationHandler { private MapValidationHandler? _next; public MapValidationHandler SetNext(MapValidationHandler next){_next=next;return next;} public ValidationResult Handle(MapMarker marker){var result=Check(marker);return !result.IsValid?result:_next?.Handle(marker)??new(true,"Все проверки пройдены.");} protected abstract ValidationResult Check(MapMarker marker); }
public sealed class CoordinateHandler : MapValidationHandler { protected override ValidationResult Check(MapMarker m)=>m.Latitude is >= -90 and <= 90 && m.Longitude is >= -180 and <= 180?new(true,"Координаты корректны"):new(false,"Координаты вне допустимого диапазона."); }
public sealed class NameHandler : MapValidationHandler { protected override ValidationResult Check(MapMarker m)=>!string.IsNullOrWhiteSpace(m.Name)?new(true,"Название заполнено"):new(false,"Название обязательно."); }
public sealed class UniqueIdHandler : MapValidationHandler { private readonly HashSet<string> _ids; public UniqueIdHandler(IEnumerable<string> ids)=>_ids=ids.ToHashSet(); protected override ValidationResult Check(MapMarker m)=>!_ids.Contains(m.Id)?new(true,"Идентификатор уникален"):new(false,"Такой идентификатор уже существует."); }
public static class Program { public static void Main(){Console.WriteLine("ЛР 8. Chain of Responsibility");var first=new CoordinateHandler();first.SetNext(new NameHandler()).SetNext(new UniqueIdHandler(MapData.Sample.Select(x=>x.Id)));var candidate=new MapMarker("new-1","Новая точка",45.05,41.97);var result=first.Handle(candidate);Console.WriteLine(result.Message);Console.WriteLine("Допуск: "+result.IsValid);} }
