using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public sealed record MapMarker(string Id, string Name, double Latitude, double Longitude, string Category = "Объект");
public static class MapData
{
    public static IReadOnlyList<MapMarker> Sample { get; } = new[]
    {
        new MapMarker("m1", "Главный корпус СКФУ", 45.0448, 41.9690, "Университет"),
        new MapMarker("m2", "Парк Победы", 45.0428, 41.9731, "Парк"),
        new MapMarker("m3", "Крепостная гора", 45.0445, 41.9680, "Достопримечательность")
    };
}
public interface IMapCommand { void Execute(); void Undo(); }
public sealed class MapDocument
{
    private readonly List<MapMarker> _markers = new();
    public IReadOnlyList<MapMarker> Markers => _markers.AsReadOnly();
    public bool Contains(string id) => _markers.Any(x => x.Id == id);
    public void Add(MapMarker marker) { if (Contains(marker.Id)) throw new InvalidOperationException($"Маркер {marker.Id} уже существует."); _markers.Add(marker); }
    public bool Remove(string id) { var item = _markers.FirstOrDefault(x => x.Id == id); return item != null && _markers.Remove(item); }
}
public sealed class AddMarkerCommand : IMapCommand
{
    private readonly MapDocument _document; private readonly MapMarker _marker; private bool _executed;
    public AddMarkerCommand(MapDocument document, MapMarker marker) { _document=document; _marker=marker; }
    public void Execute() { if (_executed) return; _document.Add(_marker); _executed=true; }
    public void Undo() { if (!_executed) return; _document.Remove(_marker.Id); _executed=false; }
}
public sealed class RemoveMarkerCommand : IMapCommand
{
    private readonly MapDocument _document; private readonly MapMarker _marker; private bool _executed;
    public RemoveMarkerCommand(MapDocument document, MapMarker marker) { _document=document; _marker=marker; }
    public void Execute() { if (_executed) return; if (!_document.Remove(_marker.Id)) throw new InvalidOperationException("Маркер для удаления не найден."); _executed=true; }
    public void Undo() { if (!_executed) return; _document.Add(_marker); _executed=false; }
}
public sealed class MapCommandHistory
{
    private readonly Stack<IMapCommand> _undo=new(); private readonly Stack<IMapCommand> _redo=new();
    public void Run(IMapCommand command) { command.Execute(); _undo.Push(command); _redo.Clear(); }
    public bool Undo() { if (_undo.Count==0) return false; var c=_undo.Pop(); c.Undo(); _redo.Push(c); return true; }
    public bool Redo() { if (_redo.Count==0) return false; var c=_redo.Pop(); c.Execute(); _undo.Push(c); return true; }
}
public sealed class MapMarkerCollection : IEnumerable<MapMarker>
{
    private readonly IReadOnlyList<MapMarker> _items; public MapMarkerCollection(IEnumerable<MapMarker> items)=>_items=items.ToArray();
    public IEnumerator<MapMarker> GetEnumerator()=>_items.GetEnumerator(); IEnumerator IEnumerable.GetEnumerator()=>GetEnumerator();
}
public static class Program
{
    public static void Main() { Console.WriteLine("ЛР 7. Command + Iterator"); var doc=new MapDocument(); var history=new MapCommandHistory();
        history.Run(new AddMarkerCommand(doc,MapData.Sample[0])); history.Run(new AddMarkerCommand(doc,MapData.Sample[1]));
        Console.WriteLine($"После добавления: {doc.Markers.Count}"); history.Undo(); Console.WriteLine($"После Undo: {doc.Markers.Count}"); history.Redo(); Console.WriteLine($"После Redo: {doc.Markers.Count}");
        foreach(var marker in new MapMarkerCollection(doc.Markers)) Console.WriteLine(marker.Name);
    }
}
