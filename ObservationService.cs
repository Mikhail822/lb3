using System.Threading.Tasks;

public class ObservationService : IObservationService
{
    private readonly IObservationRepository _observationRepository;
    private readonly ISpeciesRepository _speciesRepository;
    private readonly IProtectedAreaRepository _areaRepository;
    private readonly IValidationService _validationService;

    public ObservationService(
        IObservationRepository observationRepository,
        ISpeciesRepository speciesRepository,
        IProtectedAreaRepository areaRepository,
        IValidationService validationService)
    {
        _observationRepository = observationRepository;
        _speciesRepository = speciesRepository;
        _areaRepository = areaRepository;
        _validationService = validationService;
    }

    // Пример метода регистрации наблюдения
    public async Task<bool> RegisterObservationAsync(ObservationDto dto, string username)
    {
        if (!_validationService.ValidateCoordinates(dto.Latitude, dto.Longitude))
            return false;

        var species = await _speciesRepository.GetByIdAsync(dto.SpeciesId);
        var area = await _areaRepository.GetByIdAsync(dto.AreaId);
        if (species == null || area == null)
            return false;

        var observation = new Observation
        {
            SpeciesId = dto.SpeciesId,
            ProtectedAreaId = dto.AreaId,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            Count = dto.Count,
            DateTime = dto.DateTime,
            ObserverUserName = username,
            Notes = dto.Notes
        };

        await _observationRepository.AddAsync(observation);
        return true;
    }
}
