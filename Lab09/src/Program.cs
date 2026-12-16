using System;
using System.Collections.Generic;
using System.Linq;

public sealed record MapMarker(string Id,string Name,double Latitude,double Longitude,string Category="Объект");
public static class MapData { public static IReadOnlyList<MapMarker> Sample {get;}=new[]{new MapMarker("m1","Главный корпус СКФУ",45.0448,41.9690),new MapMarker("m2","Парк Победы",45.0428,41.9731),new MapMarker("m3","Крепостная гора",45.0445,41.9680)}; }
public sealed class MapDocument { private List<MapMarker> _markers=new(); public IReadOnlyList<MapMarker> Markers=>_markers.AsReadOnly(); public void Set(IEnumerable<MapMarker> markers)=>_markers=markers.ToList(); public MapMemento Save()=>new(_markers); public void Restore(MapMemento state)=>_markers=state.Markers.ToList(); }
public sealed class MapMemento { internal IReadOnlyList<MapMarker> Markers{get;} internal MapMemento(IEnumerable<MapMarker> markers)=>Markers=markers.ToArray(); }
public sealed class MapHistory { private readonly Stack<MapMemento> _states=new(); public void Backup(MapDocument doc)=>_states.Push(doc.Save()); public bool Undo(MapDocument doc){if(_states.Count==0)return false;doc.Restore(_states.Pop());return true;} }
public interface IMapMediator { void Notify(object sender,string action); }
public abstract class MapWidget { protected MapWidget(IMapMediator mediator)=>Mediator=mediator; protected IMapMediator Mediator{get;} }
public sealed class MapSearchPanel:MapWidget { public MapSearchPanel(IMapMediator m):base(m){} public string Query{get;set;}="Парк"; public void Search()=>Mediator.Notify(this,"search"); public void SaveSnapshot()=>Mediator.Notify(this,"save"); public void Undo()=>Mediator.Notify(this,"undo"); }
public sealed class MapListPanel:MapWidget { public MapListPanel(IMapMediator m):base(m){} public MapMarker? Selected{get;private set;} public void Show(IEnumerable<MapMarker> markers){var list=markers.ToList();Selected=list.FirstOrDefault();Console.WriteLine("Найдено: "+string.Join(", ",list.Select(x=>x.Name)));} public void Select()=>Mediator.Notify(this,"select"); }
public sealed class MapCanvas:MapWidget { public MapCanvas(IMapMediator m):base(m){} public void Focus(MapMarker marker)=>Console.WriteLine("Фокус карты: "+marker.Name); }
public sealed class MapMediator:IMapMediator
{
    private readonly MapSearchPanel _search; private readonly MapListPanel _list; private readonly MapCanvas _canvas; private readonly MapDocument _document; private readonly MapHistory _history;
    public MapMediator(MapDocument document,MapHistory history){_document=document;_history=history;_search=new(this);_list=new(this);_canvas=new(this);SearchPanel=_search;ListPanel=_list;Canvas=_canvas;}
    public MapSearchPanel SearchPanel{get;} public MapListPanel ListPanel{get;} public MapCanvas Canvas{get;}
    public void Notify(object sender,string action){switch(action){case "search":_list.Show(MapData.Sample.Where(x=>x.Name.Contains(_search.Query,StringComparison.OrdinalIgnoreCase)));break;case "select":if(_list.Selected is { } selected)_canvas.Focus(selected);break;case "save":_history.Backup(_document);Console.WriteLine("Снимок документа сохранён.");break;case "undo":Console.WriteLine(_history.Undo(_document)?"Состояние документа восстановлено.":"Нет сохранённых состояний.");break;}}
}
public static class Program { public static void Main(){Console.WriteLine("ЛР 9. Mediator + Memento");var doc=new MapDocument();var history=new MapHistory();var mediator=new MapMediator(doc,history);mediator.SearchPanel.Search();mediator.ListPanel.Select();mediator.SearchPanel.SaveSnapshot();doc.Set(MapData.Sample);Console.WriteLine("Объектов после изменения: "+doc.Markers.Count);mediator.SearchPanel.Undo();Console.WriteLine("Объектов после восстановления: "+doc.Markers.Count);} }
