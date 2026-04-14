#nullable enable
using CareTrack.Web.Data;
using CareTrack.Web.Entities;
using Microsoft.EntityFrameworkCore;

namespace CareTrack.Web.Services;

public class PatientDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class PatientService(CareTrackDbContext db) : IPatientService
{
    public async Task<List<PatientDto>> GetAllAsync()
    {
        return await db.Patients.Select(p => new PatientDto
        {
            Id = p.Id,
            Name = p.Name,
            Email = p.Email,
            IsActive = p.IsActive
        }).ToListAsync();
    }

    public async Task<PatientDto?> AddAsync(PatientDto dto)
    {
        var patient = new Patient
        {
            Name = dto.Name,
            Email = dto.Email,
            IsActive = dto.IsActive
        };
        db.Patients.Add(patient);
        await db.SaveChangesAsync();
        dto.Id = patient.Id;
        return dto;
    }
}
