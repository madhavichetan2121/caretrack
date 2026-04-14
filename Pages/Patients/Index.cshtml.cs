#nullable enable
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CareTrack.Web.Entities;
using CareTrack.Web.Data;

namespace CareTrack.Web.Pages.Patients;

public class IndexModel(CareTrackDbContext db) : PageModel
{
    public List<PatientViewModel> Patients { get; set; } = new();

    public async Task OnGetAsync()
    {
        Patients = await db.Patients
            .Select(p => new PatientViewModel
            {
                Name = p.Name,
                Email = p.Email,
                IsActive = true // Placeholder, update as needed
            })
            .ToListAsync();
    }

    public class PatientViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
