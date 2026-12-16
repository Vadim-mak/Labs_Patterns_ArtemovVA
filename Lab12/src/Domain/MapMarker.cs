namespace Domain;

public sealed record MapMarker
{
    public string Id { get; }
    public string Name { get; }
    public double Latitude { get; }
    public double Longitude { get; }

    private MapMarker(string id,string name,double latitude,double longitude)
    { Id=id; Name=name; Latitude=latitude; Longitude=longitude; }

    public static MapMarker Create(string id,string name,double latitude,double longitude)
    {
        if(string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Идентификатор обязателен.",nameof(id));
        if(string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Название обязательно.",nameof(name));
        if(!double.IsFinite(latitude)||latitude < -90||latitude > 90) throw new ArgumentOutOfRangeException(nameof(latitude));
        if(!double.IsFinite(longitude)||longitude < -180||longitude > 180) throw new ArgumentOutOfRangeException(nameof(longitude));
        return new MapMarker(id,name,latitude,longitude);
    }
}
