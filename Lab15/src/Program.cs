using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

public sealed record MapMarker(string Id,string Name,double Latitude,double Longitude,string Category="Объект");
public static class MapData { public static IReadOnlyList<MapMarker> Sample {get;}=new[]{new MapMarker("m1","Главный корпус СКФУ",45.0448,41.9690),new MapMarker("m2","Парк Победы",45.0428,41.9731),new MapMarker("m3","Крепостная гора",45.0445,41.9680)}; }
public sealed class MapEnrichmentService:IDisposable
{
    private readonly SemaphoreSlim _limit; private bool _disposed;
    public MapEnrichmentService(int maxParallel){if(maxParallel<=0)throw new ArgumentOutOfRangeException(nameof(maxParallel),"Число параллельных операций должно быть положительным.");_limit=new SemaphoreSlim(maxParallel,maxParallel);}
    private static string BuildCard(MapMarker marker,CancellationToken cancellationToken){cancellationToken.ThrowIfCancellationRequested();var coordinateText=$"{marker.Latitude:F3}; {marker.Longitude:F3}";return $"Карточка подготовлена: {marker.Name} ({coordinateText})";}
    public async Task<string> EnrichAsync(MapMarker marker,CancellationToken cancellationToken=default){ObjectDisposedException.ThrowIf(_disposed,this);ArgumentNullException.ThrowIfNull(marker);await _limit.WaitAsync(cancellationToken).ConfigureAwait(false);try{return await Task.Run(()=>BuildCard(marker,cancellationToken),cancellationToken).ConfigureAwait(false);}finally{_limit.Release();}}
    public async Task<IReadOnlyList<string>> ProcessAsync(IEnumerable<MapMarker> markers,CancellationToken cancellationToken=default){ObjectDisposedException.ThrowIf(_disposed,this);ArgumentNullException.ThrowIfNull(markers);var snapshot=markers.ToArray();return await Task.WhenAll(snapshot.Select(marker=>EnrichAsync(marker,cancellationToken))).ConfigureAwait(false);}
    public void Dispose(){if(_disposed)return;_disposed=true;_limit.Dispose();}
}
public static class Program { public static async Task Main(){Console.WriteLine("ЛР 15. Thread Pool");using var service=new MapEnrichmentService(2);var results=await service.ProcessAsync(MapData.Sample);foreach(var result in results)Console.WriteLine(result);Console.WriteLine("Задания завершены.");} }
