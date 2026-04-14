
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddRazorPages();
builder.Services.AddDbContext<CareTrack.Web.Data.CareTrackDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("CareTrackDb")));

builder.Services.AddScoped<CareTrack.Web.Services.IPatientService, CareTrack.Web.Services.PatientService>();
builder.Services.AddScoped<CareTrack.Web.Services.IAppointmentService, CareTrack.Web.Services.AppointmentService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

// Minimal API endpoints
app.MapGet("/api/patients", async (CareTrack.Web.Services.IPatientService service) =>
{
    var patients = await service.GetAllAsync();
    return Results.Ok(patients);
});

app.MapPost("/api/patients", async (CareTrack.Web.Services.IPatientService service, CareTrack.Web.Services.PatientDto dto) =>
{
    var created = await service.AddAsync(dto);
    return created is not null ? Results.Created($"/api/patients/{created.Id}", created) : Results.BadRequest();
});

app.MapPost("/api/appointments", async (CareTrack.Web.Services.IAppointmentService service, CareTrack.Web.Services.AppointmentDto dto) =>
{
    var created = await service.AddAsync(dto.PatientId, dto.ScheduledAt);
    return created is not null ? Results.Created($"/api/appointments/{created.Id}", created) : Results.BadRequest();
});

app.MapPost("/api/appointments/{id}/cancel", async (int id, CareTrack.Web.Services.IAppointmentService service) =>
{
    var result = await service.CancelAsync(id);
    return result ? Results.Ok() : Results.NotFound();
});

app.Run();
