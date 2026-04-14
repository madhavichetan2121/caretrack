#nullable enable
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CareTrack.Web.Entities;
using CareTrack.Web.Data;

namespace CareTrack.Web.Pages.Patients;

public class CreateModel(CareTrackDbContext db) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [EmailAddress]
        public string? Email { get; set; }
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var patient = new Patient
        {
            Name = Input.FullName,
            Email = Input.Email ?? string.Empty
        };
        db.Patients.Add(patient);
        await db.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}
