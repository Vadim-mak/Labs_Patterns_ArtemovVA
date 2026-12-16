using Domain;
using Application;
namespace Infrastructure;
public sealed class InMemoryMapRepository : IMapRepository { private readonly List<MapMarker> _items=new(); public void Add(MapMarker marker){if(_items.Any(x=>x.Id==marker.Id))throw new InvalidOperationException("Маркер с таким ID уже существует.");_items.Add(marker);} public IReadOnlyList<MapMarker> GetAll()=>_items.AsReadOnly(); }
