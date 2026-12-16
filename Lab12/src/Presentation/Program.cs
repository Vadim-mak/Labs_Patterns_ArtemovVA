using Application;
using Domain;
using Infrastructure;

Console.WriteLine("ЛР 12. Clean Architecture");
IMapRepository repository=new InMemoryMapRepository();
var addMarker=new AddMarkerUseCase(repository);
addMarker.Execute(MapMarker.Create("a1","Центральная площадь",45.04,41.97));
foreach(var marker in repository.GetAll()) Console.WriteLine($"{marker.Name}: {marker.Latitude}, {marker.Longitude}");
