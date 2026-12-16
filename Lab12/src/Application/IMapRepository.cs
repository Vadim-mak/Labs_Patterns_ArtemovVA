using Domain;
namespace Application;
public interface IMapRepository { void Add(MapMarker marker); IReadOnlyList<MapMarker> GetAll(); }
