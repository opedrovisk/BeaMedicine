using BeaMedicine.Application.DTOs;
using BeaMedicine.Domain.Enums;
using BeaMedicine.Application.Interfaces;
using BeaMedicine.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BeaMedicine.API.Controllers
{
    [ApiController]
    [Route("api/patient")]
    [Authorize(Roles = "Patient")]
    public class PatientController : ControllerBase
    {
        private static readonly string[] AllowedPhotoExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaxPhotoSizeBytes = 3 * 1024 * 1024; // 3 MB

        private readonly IAppointmentService _appointmentService;
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public PatientController(IAppointmentService appointmentService, AppDbContext context, IWebHostEnvironment environment)
        {
            _appointmentService = appointmentService;
            _context = context;
            _environment = environment;
        }

        // GET api/patient/appointments/upcoming
        [HttpGet("appointments/upcoming")]
        public async Task<IActionResult> GetUpcoming()
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (identityUserId is null) return Unauthorized();

            var patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.IdentityUserId == identityUserId);

            if (patient is null) return NotFound(new { message = "Paciente não encontrado." });

            var appointments = await _appointmentService.GetByPatientAsync(patient.Id);

            var upcoming = appointments
                .Where(a => a.AppointmentDate >= DateTime.UtcNow
                         && a.Status != "Cancelled")
                .OrderBy(a => a.AppointmentDate);

            return Ok(upcoming);
        }

        // GET api/patient/appointments/history
        [HttpGet("appointments/history")]
        public async Task<IActionResult> GetHistory()
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (identityUserId is null) return Unauthorized();

            var patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.IdentityUserId == identityUserId);

            if (patient is null) return NotFound(new { message = "Paciente não encontrado." });

            var appointments = await _appointmentService.GetByPatientAsync(patient.Id);

            var history = appointments
                .Where(a => a.AppointmentDate < DateTime.UtcNow
                         || a.Status == "Cancelled"
                         || a.Status == "Completed")
                .OrderByDescending(a => a.AppointmentDate);

            return Ok(history);
        }

        // POST api/patient/appointments
        [HttpPost("appointments")]
        public async Task<IActionResult> RequestAppointment([FromBody] AppointmentDto dto)
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (identityUserId is null) return Unauthorized();

            var patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.IdentityUserId == identityUserId);

            if (patient is null) return NotFound(new { message = "Paciente não encontrado." });

            dto.PatientId = patient.Id;
            dto.Status = "Requested";

            var appointmentId = await _appointmentService.RequestAppointmentAsync(dto);

            return CreatedAtAction(nameof(GetUpcoming), new { id = appointmentId }, new { id = appointmentId });
        }

        // DELETE api/patient/appointments/{id}
        [HttpDelete("appointments/{id:guid}")]
        public async Task<IActionResult> CancelAppointment(Guid id)
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (identityUserId is null) return Unauthorized();

            var patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.IdentityUserId == identityUserId);

            if (patient is null) return NotFound(new { message = "Paciente não encontrado." });

            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(a => a.Id == id && a.PatientId == patient.Id);

            if (appointment is null)
                return NotFound(new { message = "Consulta não encontrada." });

            if (appointment.Status == Domain.Enums.AppointmentStatus.Cancelled)
                return BadRequest(new { message = "Consulta já está cancelada." });

            await _appointmentService.CancelAppointmentAsync(id);

            return NoContent();
        }

        // PATCH api/patient/appointments/{id}/reschedule
        [HttpPatch("appointments/{id:guid}/reschedule")]
        public async Task<IActionResult> RescheduleAppointment(Guid id, [FromBody] RescheduleRequest request)
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (identityUserId is null) return Unauthorized();

            var patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.IdentityUserId == identityUserId);

            if (patient is null) return NotFound(new { message = "Paciente não encontrado." });

            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(a => a.Id == id && a.PatientId == patient.Id);

            if (appointment is null)
                return NotFound(new { message = "Consulta não encontrada." });

            if (appointment.Status != Domain.Enums.AppointmentStatus.Confirmed
                && appointment.Status != Domain.Enums.AppointmentStatus.PendingDoctorApproval)
                return BadRequest(new { message = "Esta consulta não pode ser reagendada." });

            if (request.NewDate <= DateTime.UtcNow)
                return BadRequest(new { message = "Escolha uma data futura." });

            await _appointmentService.RescheduleAppointmentAsync(id, request.NewDate);

            return NoContent();
        }

        // GET api/patient/me
        [HttpGet("me")]
        public async Task<IActionResult> GetMe()
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (identityUserId is null) return Unauthorized();

            var patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.IdentityUserId == identityUserId);

            if (patient is null) return NotFound(new { message = "Paciente não encontrado." });

            return Ok(new
            {
                patient.Id,
                patient.Name,
                patient.Email,
                patient.PhoneNumber,
                patient.BirthDate,
                patient.CEP,
                patient.ProfilePictureUrl
            });
        }

        // PUT api/patient/me
        [HttpPut("me")]
        public async Task<IActionResult> UpdateMe([FromBody] UpdateProfileRequest request)
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (identityUserId is null) return Unauthorized();

            var patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.IdentityUserId == identityUserId);

            if (patient is null) return NotFound(new { message = "Paciente não encontrado." });

            if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.PhoneNumber) || string.IsNullOrWhiteSpace(request.CEP))
                return BadRequest(new { message = "Nome, telefone e CEP são obrigatórios." });

            patient.UpdateProfile(request.Name, request.PhoneNumber, request.CEP, request.BirthDate);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                patient.Id,
                patient.Name,
                patient.Email,
                patient.PhoneNumber,
                patient.BirthDate,
                patient.CEP,
                patient.ProfilePictureUrl
            });
        }

        // POST api/patient/me/photo
        [HttpPost("me/photo")]
        public async Task<IActionResult> UploadPhoto(IFormFile file)
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (identityUserId is null) return Unauthorized();

            var patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.IdentityUserId == identityUserId);

            if (patient is null) return NotFound(new { message = "Paciente não encontrado." });

            if (file is null || file.Length == 0)
                return BadRequest(new { message = "Selecione um arquivo de imagem." });

            if (file.Length > MaxPhotoSizeBytes)
                return BadRequest(new { message = "A imagem deve ter no máximo 3 MB." });

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedPhotoExtensions.Contains(extension))
                return BadRequest(new { message = "Formato inválido. Use JPG, PNG ou WEBP." });

            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "profile-pictures");
            Directory.CreateDirectory(uploadsFolder);

            // remove a foto anterior, se existir, antes de salvar a nova
            if (!string.IsNullOrWhiteSpace(patient.ProfilePictureUrl))
            {
                var previousLocalPath = GetLocalPathFromUrl(patient.ProfilePictureUrl);
                if (previousLocalPath is not null && System.IO.File.Exists(previousLocalPath))
                    System.IO.File.Delete(previousLocalPath);
            }

            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var publicUrl = $"{Request.Scheme}://{Request.Host}/uploads/profile-pictures/{fileName}";
            patient.SetProfilePicture(publicUrl);
            await _context.SaveChangesAsync();

            return Ok(new { profilePictureUrl = publicUrl });
        }

        // DELETE api/patient/me/photo
        [HttpDelete("me/photo")]
        public async Task<IActionResult> DeletePhoto()
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (identityUserId is null) return Unauthorized();

            var patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.IdentityUserId == identityUserId);

            if (patient is null) return NotFound(new { message = "Paciente não encontrado." });

            if (!string.IsNullOrWhiteSpace(patient.ProfilePictureUrl))
            {
                var localPath = GetLocalPathFromUrl(patient.ProfilePictureUrl);
                if (localPath is not null && System.IO.File.Exists(localPath))
                    System.IO.File.Delete(localPath);
            }

            patient.SetProfilePicture(null);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private string? GetLocalPathFromUrl(string? profilePictureUrl)
        {
            if (string.IsNullOrWhiteSpace(profilePictureUrl)) return null;

            var relativePath = Uri.TryCreate(profilePictureUrl, UriKind.Absolute, out var uri)
                ? uri.AbsolutePath
                : profilePictureUrl;

            return Path.Combine(_environment.WebRootPath, relativePath.TrimStart('/'));
        }

        // GET api/patient/doctors
        [HttpGet("doctors")]
        public async Task<IActionResult> GetDoctors()
        {
            var doctors = await _context.Doctors
                .Select(d => new
                {
                    d.Id,
                    d.Name,
                    Speciality = d.Speciality.ToString()
                })
                .ToListAsync();

            return Ok(doctors);
        }
    }

    public record UpdateProfileRequest(string Name, string PhoneNumber, string CEP, DateTime BirthDate);
    public record RescheduleRequest(DateTime NewDate);
}