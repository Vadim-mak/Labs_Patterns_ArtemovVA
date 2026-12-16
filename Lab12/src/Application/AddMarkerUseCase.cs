using Domain;
namespace Application;
public sealed class AddMarkerUseCase { private readonly IMapRepository _repository; public AddMarkerUseCase(IMapRepository repository)=>_repository=repository??throw new ArgumentNullException(nameof(repository)); public void Execute(MapMarker marker){ArgumentNullException.ThrowIfNull(marker);_repository.Add(marker);} }
