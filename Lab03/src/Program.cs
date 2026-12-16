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

public interface IExternalCoordinateSource { (int LatDeg,int LatMin,double LatSec,int LonDeg,int LonMin,double LonSec) ReadDms(); }
public sealed class SurveyDevice : IExternalCoordinateSource { public (int,int,double,int,int,double) ReadDms() => (45,2,41,41,58,8.4); }
public interface ICoordinateProvider { (double Latitude,double Longitude) GetCoordinates(); }
public sealed class DmsCoordinateAdapter : ICoordinateProvider
{
    private readonly IExternalCoordinateSource _source; public DmsCoordinateAdapter(IExternalCoordinateSource source)=>_source=source;
    public (double Latitude,double Longitude) GetCoordinates() { var d=_source.ReadDms(); return (d.LatDeg+d.LatMin/60d+d.LatSec/3600d,d.LonDeg+d.LonMin/60d+d.LonSec/3600d); }
}
public interface IMapRenderer { void Render(string title,(double Latitude,double Longitude) point); }
public sealed class VectorRenderer : IMapRenderer { public void Render(string title,(double Latitude,double Longitude) p)=>Console.WriteLine($"SVG: {title} [{p.Latitude:F5}; {p.Longitude:F5}]"); }
public sealed class RasterRenderer : IMapRenderer { public void Render(string title,(double Latitude,double Longitude) p)=>Console.WriteLine($"Raster: {title} [{p.Latitude:F5}; {p.Longitude:F5}]"); }
public sealed class MapView { private readonly IMapRenderer _renderer; public MapView(IMapRenderer renderer)=>_renderer=renderer; public void Show(string title,(double Latitude,double Longitude) p)=>_renderer.Render(title,p); }
public static class Program { public static void Main(){ Console.WriteLine("ЛР 3. Adapter + Bridge"); ICoordinateProvider gps=new DmsCoordinateAdapter(new SurveyDevice()); var point=gps.GetCoordinates(); new MapView(new VectorRenderer()).Show("Объект съёмки",point); new MapView(new RasterRenderer()).Show("Объект съёмки",point); } }
