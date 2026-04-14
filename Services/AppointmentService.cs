#nullable enable
using CareTrack.Web.Data;
using CareTrack.Web.Entities;
using Microsoft.EntityFrameworkCore;

namespace CareTrack.Web.Services;

public class AppointmentDto
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public DateTime ScheduledAt { get; set; }
}

public class AppointmentService(CareTrackDbContext db) : IAppointmentService
{
    public async Task<AppointmentDto?> AddAsync(int patientId, DateTime scheduledAt)
    {
        var patient = await db.Patients.FirstOrDefaultAsync(p => p.Id == patientId && p.IsActive);
        if (patient == null || scheduledAt <= DateTime.Now)
            return null;
        var appt = new Appointment
        {
            PatientId = patientId,
            ScheduledAt = scheduledAt
        };
        db.Appointments.Add(appt);
        await db.SaveChangesAsync();
        return new AppointmentDto
        {
            Id = appt.Id,
            PatientId = appt.PatientId,
            PatientName = patient.Name,
            ScheduledAt = appt.ScheduledAt
        };
    }

    public async Task<bool> CancelAsync(int appointmentId)
    {
        var appt = await db.Appointments.FirstOrDefaultAsync(a => a.Id == appointmentId);
        if (appt == null || appt.IsCanceled)
            return false;
        appt.IsCanceled = true;
        await db.SaveChangesAsync();
        return true;
    }
}
