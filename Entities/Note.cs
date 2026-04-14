#nullable enable

namespace CareTrack.Web.Entities;

public class Note
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public int? AppointmentId { get; set; }
    public Appointment? Appointment { get; set; }
}
