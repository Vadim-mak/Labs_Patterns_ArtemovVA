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

public abstract class MapComponent { public abstract void Draw(int depth=0); }
public sealed class MapLayer : MapComponent { private readonly string _name; public MapLayer(string name)=>_name=name; public override void Draw(int depth=0)=>Console.WriteLine(new string(' ',depth*2)+"Слой: "+_name); }
public sealed class LayerGroup : MapComponent { private readonly string _name; private readonly List<MapComponent> _children=new(); public LayerGroup(string name)=>_name=name; public void Add(MapComponent c)=>_children.Add(c); public override void Draw(int depth=0){ Console.WriteLine(new string(' ',depth*2)+"Группа: "+_name); foreach(var c in _children)c.Draw(depth+1); } }
public interface IMarkerView { string Render(); }
public sealed class BasicMarker : IMarkerView { private readonly string _name; public BasicMarker(string name)=>_name=name; public string Render()=> "📍 "+_name; }
public abstract class MarkerDecorator : IMarkerView { protected readonly IMarkerView Inner; protected MarkerDecorator(IMarkerView inner)=>Inner=inner; public abstract string Render(); }
public sealed class LabelDecorator : MarkerDecorator { public LabelDecorator(IMarkerView i):base(i){} public override string Render()=>Inner.Render()+" [подпись]"; }
public sealed class HighlightDecorator : MarkerDecorator { public HighlightDecorator(IMarkerView i):base(i){} public override string Render()=>Inner.Render()+" [выделен]"; }
public static class Program { public static void Main(){ Console.WriteLine("ЛР 4. Composite + Decorator"); var root=new LayerGroup("Карта"); var poi=new LayerGroup("Объекты"); poi.Add(new MapLayer("Парки")); poi.Add(new MapLayer("Музеи")); root.Add(new MapLayer("Дороги")); root.Add(poi); root.Draw(); IMarkerView marker=new HighlightDecorator(new LabelDecorator(new BasicMarker("Парк Победы"))); Console.WriteLine(marker.Render()); } }
