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

public interface IMapDataSource { MapMarker? GetById(string id); }
public sealed class RemoteMapDataSource : IMapDataSource { public MapMarker? GetById(string id){Console.WriteLine("Запрос к удалённому источнику...");return MapData.Sample.FirstOrDefault(x=>x.Id==id);} }
public sealed class ProtectedCachedMapProxy : IMapDataSource
{
    private readonly IMapDataSource _real; private readonly bool _canRead; private readonly Dictionary<string,MapMarker?> _cache=new();
    public ProtectedCachedMapProxy(IMapDataSource real,bool canRead){_real=real;_canRead=canRead;}
    public MapMarker? GetById(string id){if(!_canRead)throw new UnauthorizedAccessException("Доступ к карте запрещён.");if(!_cache.ContainsKey(id))_cache[id]=_real.GetById(id);else Console.WriteLine("Данные получены из кеша.");return _cache[id];}
}
public static class Program { public static void Main(){Console.WriteLine("ЛР 6. Proxy");IMapDataSource map=new ProtectedCachedMapProxy(new RemoteMapDataSource(),true);Console.WriteLine(map.GetById("m1")?.Name);Console.WriteLine(map.GetById("m1")?.Name);try{new ProtectedCachedMapProxy(new RemoteMapDataSource(),false).GetById("m2");}catch(UnauthorizedAccessException e){Console.WriteLine(e.Message);}} }
