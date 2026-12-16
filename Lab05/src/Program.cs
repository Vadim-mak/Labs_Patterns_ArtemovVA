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

public sealed record MarkerStyle(string Icon,string Color);
public sealed class MarkerStyleFactory { private readonly Dictionary<string,MarkerStyle> _styles=new(); public MarkerStyle Get(string category){ if(!_styles.TryGetValue(category,out var style)){style=category switch{"Парк"=>new("tree","green"),"Музей"=>new("museum","brown"),_=>new("pin","blue")};_styles[category]=style;}return style;} public int SharedStyleCount=>_styles.Count; }
public sealed class MapSubsystem { public List<MapMarker> Load()=>MapData.Sample; public IEnumerable<MapMarker> Search(string q)=>Load().Where(x=>x.Name.Contains(q,StringComparison.OrdinalIgnoreCase)); public void Draw(IEnumerable<MapMarker> markers,MarkerStyleFactory styles){foreach(var m in markers){var s=styles.Get(m.Category);Console.WriteLine($"{s.Icon}/{s.Color}: {m.Name}");}} }
public sealed class InteractiveMapFacade { private readonly MapSubsystem _map=new(); private readonly MarkerStyleFactory _styles=new(); public void Open(string query){var data=string.IsNullOrWhiteSpace(query)?_map.Load():_map.Search(query);_map.Draw(data,_styles);Console.WriteLine($"Общих стилей: {_styles.SharedStyleCount}");} }
public static class Program { public static void Main(){Console.WriteLine("ЛР 5. Facade + Flyweight");new InteractiveMapFacade().Open("");} }
