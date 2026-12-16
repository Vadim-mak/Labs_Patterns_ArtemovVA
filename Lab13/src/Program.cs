using System;
using System.Threading;

public enum CircuitState { Closed, Open, HalfOpen }
public interface IGeocodingClient { string Lookup(string placeName); }
public sealed class FakeGeocodingClient:IGeocodingClient { private int _calls; public string Lookup(string placeName){if(string.IsNullOrWhiteSpace(placeName))throw new ArgumentException("Название места обязательно.",nameof(placeName));var call=Interlocked.Increment(ref _calls);if(call<=2)throw new TimeoutException("Сервис геокодирования временно недоступен.");return "Координаты найдены для "+placeName;} }
public sealed class CircuitBreaker
{
    private readonly object _sync=new(); private readonly int _threshold; private readonly TimeSpan _openFor; private int _failures; private DateTime _openedAt; private bool _probeInProgress; private CircuitState _state=CircuitState.Closed;
    public CircuitState State {get{lock(_sync)return _state;}}
    public CircuitBreaker(int threshold,TimeSpan openFor){if(threshold<=0)throw new ArgumentOutOfRangeException(nameof(threshold));if(openFor<=TimeSpan.Zero)throw new ArgumentOutOfRangeException(nameof(openFor));_threshold=threshold;_openFor=openFor;}
    public T Execute<T>(Func<T> action)
    {
        ArgumentNullException.ThrowIfNull(action);bool isProbe=false;
        lock(_sync){if(_state==CircuitState.Open){if(DateTime.UtcNow-_openedAt<_openFor)throw new InvalidOperationException("Circuit is OPEN: запрос временно отклонён.");_state=CircuitState.HalfOpen;}
            if(_state==CircuitState.HalfOpen){if(_probeInProgress)throw new InvalidOperationException("Проверочный запрос уже выполняется.");_probeInProgress=true;isProbe=true;}}
        try{var result=action();lock(_sync){_failures=0;_state=CircuitState.Closed;_probeInProgress=false;}return result;}
        catch{lock(_sync){_failures++;if(isProbe||_failures>=_threshold){_state=CircuitState.Open;_openedAt=DateTime.UtcNow;}_probeInProgress=false;}throw;}
    }
}
public sealed class GeocodingClient:IGeocodingClient { private readonly IGeocodingClient _inner; private readonly CircuitBreaker _breaker; public GeocodingClient(IGeocodingClient inner,CircuitBreaker breaker){_inner=inner??throw new ArgumentNullException(nameof(inner));_breaker=breaker??throw new ArgumentNullException(nameof(breaker));} public CircuitState State=>_breaker.State; public string Lookup(string placeName)=>_breaker.Execute(()=>_inner.Lookup(placeName)); }
public static class Program { public static void Main(){Console.WriteLine("ЛР 13. Circuit Breaker");IGeocodingClient client=new GeocodingClient(new FakeGeocodingClient(),new CircuitBreaker(2,TimeSpan.FromMilliseconds(300)));for(int i=0;i<5;i++){try{Console.WriteLine(client.Lookup("Парк Победы"));}catch(Exception e){Console.WriteLine(e.Message+"; состояние="+((GeocodingClient)client).State);Thread.Sleep(350);}}} }
