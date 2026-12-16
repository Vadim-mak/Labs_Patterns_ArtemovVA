using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

public sealed record MapMarker(string Id,string Name,double Latitude,double Longitude,string Category="Объект");
public interface IMapRepository { void Save(MapMarker marker); MapMarker? Get(string id); IReadOnlyList<MapMarker> GetAll(); bool Delete(string id); }
public sealed class JsonMapRepository:IMapRepository
{
    private readonly string _path; private readonly object _sync=new(); private readonly JsonSerializerOptions _options=new(){WriteIndented=true};
    public JsonMapRepository(string path){if(string.IsNullOrWhiteSpace(path))throw new ArgumentException("Путь к файлу обязателен.",nameof(path));_path=Path.GetFullPath(path);}
    private List<MapMarker> Read(){if(!File.Exists(_path))return new();var json=File.ReadAllText(_path);return JsonSerializer.Deserialize<List<MapMarker>>(json)??new();}
    private void Write(List<MapMarker> items){var directory=Path.GetDirectoryName(_path)!;Directory.CreateDirectory(directory);var temp=_path+".tmp";File.WriteAllText(temp,JsonSerializer.Serialize(items,_options));File.Move(temp,_path,true);}
    public void Save(MapMarker marker){ArgumentNullException.ThrowIfNull(marker);if(string.IsNullOrWhiteSpace(marker.Id)||string.IsNullOrWhiteSpace(marker.Name))throw new ArgumentException("ID и название маркера обязательны.",nameof(marker));if(!double.IsFinite(marker.Latitude)||marker.Latitude < -90||marker.Latitude>90||!double.IsFinite(marker.Longitude)||marker.Longitude < -180||marker.Longitude>180)throw new ArgumentOutOfRangeException(nameof(marker),"Некорректные координаты.");lock(_sync){var items=Read();items.RemoveAll(x=>x.Id==marker.Id);items.Add(marker);Write(items);}}
    public MapMarker? Get(string id){if(string.IsNullOrWhiteSpace(id))throw new ArgumentException("ID обязателен.",nameof(id));lock(_sync)return Read().FirstOrDefault(x=>x.Id==id);}
    public IReadOnlyList<MapMarker> GetAll(){lock(_sync)return Read().AsReadOnly();}
    public bool Delete(string id){if(string.IsNullOrWhiteSpace(id))throw new ArgumentException("ID обязателен.",nameof(id));lock(_sync){var items=Read();var removed=items.RemoveAll(x=>x.Id==id)>0;if(removed)Write(items);return removed;}}
}
public sealed class MapCatalogService { private readonly IMapRepository _repository; public MapCatalogService(IMapRepository repository)=>_repository=repository??throw new ArgumentNullException(nameof(repository)); public void Add(MapMarker marker)=>_repository.Save(marker); public MapMarker? Find(string id)=>_repository.Get(id); public IReadOnlyList<MapMarker> List()=>_repository.GetAll(); public bool Remove(string id)=>_repository.Delete(id); }
public static class Program { public static void Main(){Console.WriteLine("ЛР 14. Repository");var path=Path.Combine(AppContext.BaseDirectory,"map-data.json");IMapRepository repository=new JsonMapRepository(path);var catalog=new MapCatalogService(repository);catalog.Add(new MapMarker("m1","Главный корпус СКФУ",45.0448,41.9690));catalog.Add(new MapMarker("m2","Парк Победы",45.0428,41.9731));foreach(var marker in catalog.List())Console.WriteLine(marker.Name);Console.WriteLine("Найдено по ID: "+(catalog.Find("m1")?.Name??"нет"));Console.WriteLine("Файл: "+path);} }
