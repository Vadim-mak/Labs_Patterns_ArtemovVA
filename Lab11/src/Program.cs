using System;
using System.Collections.Generic;
using System.Linq;

public sealed record MapMarker(string Id,string Name,double Latitude,double Longitude,string Category="Объект");
public static class MapData { public static IReadOnlyList<MapMarker> Sample {get;}=new[]{new MapMarker("m1","Главный корпус СКФУ",45.0448,41.9690),new MapMarker("m2","Парк Победы",45.0428,41.9731),new MapMarker("m3","Крепостная гора",45.0445,41.9680)}; }
public interface IRouteStrategy { IReadOnlyList<MapMarker> BuildRoute(MapMarker from,MapMarker to,IEnumerable<MapMarker>? waypoints=null); }
public sealed class DirectRouteStrategy:IRouteStrategy { public IReadOnlyList<MapMarker> BuildRoute(MapMarker from,MapMarker to,IEnumerable<MapMarker>? waypoints=null)=>new[]{from,to}; }
public sealed class WaypointRouteStrategy:IRouteStrategy
{
    public IReadOnlyList<MapMarker> BuildRoute(MapMarker from,MapMarker to,IEnumerable<MapMarker>? waypoints=null){ArgumentNullException.ThrowIfNull(from);ArgumentNullException.ThrowIfNull(to);var stops=(waypoints??Enumerable.Empty<MapMarker>()).ToArray();if(stops.Any(x=>x is null))throw new ArgumentException("Маршрут содержит пустую промежуточную точку.",nameof(waypoints));return new[]{from}.Concat(stops).Append(to).ToArray();}
}
public abstract class MapExportTemplate { public void Export(){Validate();Prepare();Write();Complete();} protected abstract void Validate(); protected virtual void Prepare()=>Console.WriteLine("Подготовка слоя карты"); protected abstract void Write(); protected virtual void Complete()=>Console.WriteLine("Экспорт завершён"); }
public sealed class TextMapExport:MapExportTemplate { protected override void Validate()=>Console.WriteLine("Проверка данных карты"); protected override void Write()=>Console.WriteLine("Записан текстовый экспорт объектов карты"); }
public static class Program { public static void Main(){Console.WriteLine("ЛР 11. Strategy + Template Method");IRouteStrategy strategy=new WaypointRouteStrategy();var route=strategy.BuildRoute(MapData.Sample[0],MapData.Sample[2],new[]{MapData.Sample[1]});Console.WriteLine("Маршрут: "+string.Join(" -> ",route.Select(x=>x.Name)));new TextMapExport().Export();} }
