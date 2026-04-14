#nullable enable
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CareTrack.Web.Entities;
using CareTrack.Web.Data;

namespace CareTrack.Web.Pages.Appointments;

public class IndexModel(CareTrackDbContext db) : PageModel
{
    public List<AppointmentViewModel> UpcomingAppointments { get; set; } = new();

        public async Task OnGetAsync()
        {
            UpcomingAppointments = await db.Appointments
                .Include(a => a.Patient)
                .Where(a => a.ScheduledAt > DateTime.Now && !a.IsCanceled)
                .OrderBy(a => a.ScheduledAt)
                .Select(a => new AppointmentViewModel
                {
                    Id = a.Id,
                    PatientName = a.Patient != null ? a.Patient.Name : "",
                    StartTime = a.ScheduledAt
                })
                .ToListAsync();
        }

    public class AppointmentViewModel
    {
            public int Id { get; set; }
            public string PatientName { get; set; } = string.Empty;
            public DateTime StartTime { get; set; }
    }
}
