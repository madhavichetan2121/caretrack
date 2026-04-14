#nullable enable
using CareTrack.Web.Services;

namespace CareTrack.Web.Services;

public interface IAppointmentService
{
    Task<AppointmentDto?> AddAsync(int patientId, DateTime scheduledAt);
    Task<bool> CancelAsync(int appointmentId);
}