#nullable enable
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CareTrack.Web.Entities;
using CareTrack.Web.Data;

namespace CareTrack.Web.Pages.Appointments;

public class ScheduleModel(CareTrackDbContext db) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();
    public List<SelectListItem> PatientOptions { get; set; } = new();

    public class InputModel
    {
        [Required]
        [Display(Name = "Patient")]
        public int? PatientId { get; set; }

        [Required]
        [Display(Name = "Start Time")]
        [DataType(DataType.DateTime)]
        public DateTime? ScheduledAt { get; set; }
    }

    public async Task OnGetAsync()
    {
        PatientOptions = await db.Patients
            .Where(p => p.IsActive)
            .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = p.Name })
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        PatientOptions = await db.Patients
            .Where(p => p.IsActive)
            .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = p.Name })
            .ToListAsync();

        if (!ModelState.IsValid)
            return Page();

        // Validate patient exists and is active
        var patient = await db.Patients.FirstOrDefaultAsync(p => p.Id == Input.PatientId && p.IsActive);
        if (patient == null)
        {
            ModelState.AddModelError("Input.PatientId", "Selected patient does not exist or is not active.");
            return Page();
        }

        // Validate appointment is in the future
        if (Input.ScheduledAt == null || Input.ScheduledAt <= DateTime.Now)
        {
            ModelState.AddModelError("Input.ScheduledAt", "Appointment must be scheduled in the future.");
            return Page();
        }

        var appointment = new Appointment
        {
            PatientId = Input.PatientId.Value,
            ScheduledAt = Input.ScheduledAt.Value
        };
        db.Appointments.Add(appointment);
        await db.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}
