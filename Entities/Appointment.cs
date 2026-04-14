#nullable enable

namespace CareTrack.Web.Entities;

public class Appointment
{
    public int Id { get; set; }
    public DateTime ScheduledAt { get; set; }
    public int PatientId { get; set; }
    public Patient? Patient { get; set; }
    public ICollection<Note> Notes { get; set; } = new List<Note>();
    public bool IsCanceled { get; set; } = false;
}
