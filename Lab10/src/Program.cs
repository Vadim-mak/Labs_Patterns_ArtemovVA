using System;
using System.Collections.Generic;
using System.Linq;

public sealed record MapMarker(string Id,string Name,double Latitude,double Longitude,string Category="Объект");
public static class MapData { public static IReadOnlyList<MapMarker> Sample {get;}=new[]{new MapMarker("m1","Главный корпус СКФУ",45.0448,41.9690),new MapMarker("m2","Парк Победы",45.0428,41.9731),new MapMarker("m3","Крепостная гора",45.0445,41.9680)}; }
public interface IMapObserver { void Update(string message); }
public sealed class ConsoleMapObserver:IMapObserver { public void Update(string message)=>Console.WriteLine("[Событие] "+message); }
public interface IMapState { string Name{get;} void Load(MapSession session); void Add(MapSession session,MapMarker marker); }
public sealed class EmptyState:IMapState { public string Name=>"Пустая"; public void Load(MapSession s)=>s.LoadCore(); public void Add(MapSession s,MapMarker m)=>throw new InvalidOperationException("Сначала загрузите карту."); }
public sealed class LoadingState:IMapState { public string Name=>"Загрузка"; public void Load(MapSession s)=>throw new InvalidOperationException("Загрузка уже выполняется."); public void Add(MapSession s,MapMarker m)=>throw new InvalidOperationException("Карта ещё загружается."); }
public sealed class ReadyState:IMapState { public string Name=>"Готова"; public void Load(MapSession s)=>s.LoadCore(); public void Add(MapSession s,MapMarker m)=>s.AddCore(m); }
public sealed class ErrorState:IMapState { public string Name=>"Ошибка"; public void Load(MapSession s)=>s.LoadCore(); public void Add(MapSession s,MapMarker m)=>throw new InvalidOperationException("Нельзя изменять карту до успешной повторной загрузки."); }
public sealed class MapSession
{
    private IMapState _state=new EmptyState(); private readonly List<IMapObserver> _observers=new(); private readonly Dictionary<string,MapMarker> _markers=new(StringComparer.Ordinal);
    public string StateName=>_state.Name; public int MarkerCount=>_markers.Count;
    public void Subscribe(IMapObserver observer){ArgumentNullException.ThrowIfNull(observer);if(!_observers.Contains(observer))_observers.Add(observer);}
    public void SetState(IMapState state){_state=state;Notify("Состояние: "+state.Name);}
    public void Load()=>_state.Load(this);
    internal void LoadCore(){SetState(new LoadingState());try{foreach(var marker in MapData.Sample)_markers[marker.Id]=marker;SetState(new ReadyState());Notify($"Загружено объектов: {_markers.Count}");}catch{SetState(new ErrorState());throw;}}
    public void Add(MapMarker marker)=>_state.Add(this,marker);
    internal void AddCore(MapMarker marker){ArgumentNullException.ThrowIfNull(marker);if(_markers.ContainsKey(marker.Id)){Notify("Повторный маркер проигнорирован: "+marker.Id);return;}_markers.Add(marker.Id,marker);Notify("Добавлен объект: "+marker.Name);}
    private void Notify(string message){foreach(var observer in _observers.ToArray())observer.Update(message);}
}
public static class Program { public static void Main(){Console.WriteLine("ЛР 10. Observer + State");var map=new MapSession();map.Subscribe(new ConsoleMapObserver());map.Load();map.Add(new MapMarker("m4","Новая точка",45.01,41.99));map.Add(new MapMarker("m4","Дубликат",45.02,41.98));Console.WriteLine($"Итог: {map.MarkerCount} объектов; состояние — {map.StateName}.");} }
