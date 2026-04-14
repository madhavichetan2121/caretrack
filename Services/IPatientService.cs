#nullable enable
using CareTrack.Web.Services;

namespace CareTrack.Web.Services;

public interface IPatientService
{
    Task<List<PatientDto>> GetAllAsync();
    Task<PatientDto?> AddAsync(PatientDto dto);
}