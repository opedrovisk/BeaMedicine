using BeaMedicine.API.Services;
using BeaMedicine.Domain.Entities;
using BeaMedicine.Domain.Enums;
using BeaMedicine.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BeaMedicine.API.Controllers
{
    [ApiController]
    [Route("api/doctor")]
    [Authorize(Roles = "Doctor")]
    public class DoctorController : ControllerBase
    {
        private static readonly string[] AllowedPhotoExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaxPhotoSizeBytes = 3 * 1024 * 1024; 

        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly AvailabilityService _availability;
        private readonly AppointmentNotifier _notifier;

        public DoctorController(
            AppDbContext context,
            IWebHostEnvironment environment,
            AvailabilityService availability,
            AppointmentNotifier notifier)
        {
            _context = context;
            _environment = environment;
            _availability = availability;
            _notifier = notifier;
        }

        // GET api/doctor/agenda?date=yyyy-MM-dd
        [HttpGet("agenda")]
        public async Task<IActionResult> GetAgenda([FromQuery] string date)
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (identityUserId is null) return Unauthorized();

            var doctor = await _context.Doctors
                .FirstOrDefaultAsync(d => d.IdentityUserId == identityUserId);

            if (doctor is null) return NotFound(new { message = "Médico não encontrado." });

            if (!DateOnly.TryParseExact(date, "yyyy-MM-dd", out var day))
                return BadRequest(new { message = "Data inválida." });

            var slots = await _availability.GetDayAsync(doctor.Id, day, forStaff: true);

            return Ok(slots);
        }

        [HttpGet("appointments")]
        public async Task<IActionResult> GetAppointments()
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (identityUserId is null) return Unauthorized();

            var doctor = await _context.Doctors
                .FirstOrDefaultAsync(d => d.IdentityUserId == identityUserId);

            if (doctor is null) return NotFound(new { message = "Médico não encontrado." });

            var appointments = await _context.Appointments
                .Where(a => a.DoctorId == doctor.Id)
                .OrderBy(a => a.AppointmentDate)
                .Select(a => new
                {
                    a.Id,
                    a.PatientId,
                    a.AppointmentDate,
                    a.Description,
                    Status = a.Status.ToString(),
                    a.CancellationReason,
                    a.Observations,
                    a.CheckedInAtUtc,
                    a.OriginalAppointmentDate
                })
                .ToListAsync();

            return Ok(appointments);
        }

        [HttpGet("appointments/pending")]
        public async Task<IActionResult> GetPending()
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (identityUserId is null) return Unauthorized();

            var doctor = await _context.Doctors
                .FirstOrDefaultAsync(d => d.IdentityUserId == identityUserId);

            if (doctor is null) return NotFound(new { message = "Médico não encontrado." });

            var appointments = await _context.Appointments
                .Where(a => a.DoctorId == doctor.Id
                         && a.AppointmentDate > DateTime.UtcNow
                         && (a.Status == AppointmentStatus.PendingDoctorApproval
                          || a.Status == AppointmentStatus.RescheduleRequested))
                .OrderBy(a => a.AppointmentDate)
                .Select(a => new
                {
                    a.Id,
                    a.PatientId,
                    a.AppointmentDate,
                    a.Description,
                    Status = a.Status.ToString(),
                    a.CancellationReason,
                    a.Observations,
                    a.CheckedInAtUtc,
                    a.OriginalAppointmentDate
                })
                .ToListAsync();

            return Ok(appointments);
        }

        [HttpPatch("appointments/{id:guid}/confirm")]
        public async Task<IActionResult> ConfirmAppointment(Guid id)
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (identityUserId is null) return Unauthorized();

            var doctor = await _context.Doctors
                .FirstOrDefaultAsync(d => d.IdentityUserId == identityUserId);

            if (doctor is null) return NotFound(new { message = "Médico não encontrado." });

            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(a => a.Id == id && a.DoctorId == doctor.Id);

            if (appointment is null)
                return NotFound(new { message = "Consulta não encontrada." });

            if (appointment.Status != AppointmentStatus.PendingDoctorApproval
                && appointment.Status != AppointmentStatus.RescheduleRequested)
                return BadRequest(new { message = "Apenas consultas solicitadas podem ser confirmadas." });

            if (appointment.AppointmentDate <= DateTime.UtcNow)
                return BadRequest(new { message = "O horário desta solicitação já passou." });

            appointment.Confirm();
            await _context.SaveChangesAsync();

            await _notifier.ConfirmedAsync(appointment);

            return Ok(new { message = "Consulta confirmada." });
        }

        [HttpPatch("appointments/{id:guid}/keep-original")]
        public async Task<IActionResult> KeepOriginalDate(Guid id)
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (identityUserId is null) return Unauthorized();

            var doctor = await _context.Doctors
                .FirstOrDefaultAsync(d => d.IdentityUserId == identityUserId);

            if (doctor is null) return NotFound(new { message = "Médico não encontrado." });

            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(a => a.Id == id && a.DoctorId == doctor.Id);

            if (appointment is null)
                return NotFound(new { message = "Consulta não encontrada." });

            if (appointment.Status != AppointmentStatus.RescheduleRequested || !appointment.OriginalAppointmentDate.HasValue)
                return BadRequest(new { message = "Esta consulta não tem um reagendamento para recusar." });

            if (appointment.OriginalAppointmentDate <= DateTime.UtcNow)
                return BadRequest(new { message = "A data original já passou. Aceite a nova data ou cancele a consulta." });

            appointment.KeepOriginalDate();
            await _context.SaveChangesAsync();

            await _notifier.KeptOriginalDateAsync(appointment);

            return Ok(new { message = "Data original mantida." });
        }

        [HttpPatch("appointments/{id:guid}/cancel")]
        public async Task<IActionResult> CancelAppointment(Guid id, [FromBody] DoctorCancelRequest request)
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (identityUserId is null) return Unauthorized();

            var doctor = await _context.Doctors
                .FirstOrDefaultAsync(d => d.IdentityUserId == identityUserId);

            if (doctor is null) return NotFound(new { message = "Médico não encontrado." });

            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(a => a.Id == id && a.DoctorId == doctor.Id);

            if (appointment is null)
                return NotFound(new { message = "Consulta não encontrada." });

            if (appointment.Status == AppointmentStatus.Cancelled)
                return BadRequest(new { message = "Consulta já está cancelada." });

            if (!appointment.CanBeCancelled)
                return BadRequest(new { message = "Consultas concluídas ou com falta não podem ser canceladas." });

            var reason = request.Reason?.Trim();
            if (string.IsNullOrWhiteSpace(reason))
                return BadRequest(new { message = "Informe o motivo do cancelamento." });
            if (reason.Length > 500)
                return BadRequest(new { message = "O motivo deve ter no máximo 500 caracteres." });

            appointment.Cancel(reason);
            await _context.SaveChangesAsync();

            await _notifier.CancelledAsync(appointment, "Doctor", reason);

            return Ok(new { message = "Consulta cancelada.", reason });
        }

        [HttpPatch("appointments/{id:guid}/complete")]
        public async Task<IActionResult> CompleteAppointment(Guid id, [FromBody] CompleteAppointmentRequest request)
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (identityUserId is null) return Unauthorized();

            var doctor = await _context.Doctors
                .FirstOrDefaultAsync(d => d.IdentityUserId == identityUserId);

            if (doctor is null) return NotFound(new { message = "Médico não encontrado." });

            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(a => a.Id == id && a.DoctorId == doctor.Id);

            if (appointment is null)
                return NotFound(new { message = "Consulta não encontrada." });

            if (appointment.Status != AppointmentStatus.Confirmed)
                return BadRequest(new { message = "Apenas consultas confirmadas podem ser finalizadas." });

            var observations = request.Observations?.Trim();
            if (string.IsNullOrWhiteSpace(observations))
                return BadRequest(new { message = "Registre as observações da consulta para finalizá-la." });
            if (observations.Length > 1000)
                return BadRequest(new { message = "As observações devem ter no máximo 1000 caracteres." });

            appointment.Complete(observations);
            await _context.SaveChangesAsync();

            await _notifier.CompletedAsync(appointment);

            return Ok(new { message = "Consulta finalizada.", observations });
        }

        // Permite completar/corrigir as observações de uma consulta concluída enquanto o relatório não foi liberado.
        [HttpPatch("appointments/{id:guid}/observations")]
        public async Task<IActionResult> UpdateObservations(Guid id, [FromBody] CompleteAppointmentRequest request)
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (identityUserId is null) return Unauthorized();

            var doctor = await _context.Doctors
                .FirstOrDefaultAsync(d => d.IdentityUserId == identityUserId);

            if (doctor is null) return NotFound(new { message = "Médico não encontrado." });

            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(a => a.Id == id && a.DoctorId == doctor.Id);

            if (appointment is null)
                return NotFound(new { message = "Consulta não encontrada." });

            if (appointment.Status != AppointmentStatus.Completed)
                return BadRequest(new { message = "Só é possível editar observações de consultas concluídas." });

            if (appointment.ReportReleasedAtUtc.HasValue)
                return BadRequest(new { message = "O relatório já foi liberado para a paciente." });

            var observations = request.Observations?.Trim();
            if (string.IsNullOrWhiteSpace(observations))
                return BadRequest(new { message = "Informe as observações da consulta." });
            if (observations.Length > 1000)
                return BadRequest(new { message = "As observações devem ter no máximo 1000 caracteres." });

            appointment.UpdateObservations(observations);
            await _context.SaveChangesAsync();

            await _notifier.CompletedAsync(appointment);

            return Ok(new { message = "Observações salvas.", observations });
        }

        [HttpGet("patients")]
        public async Task<IActionResult> GetPatients()
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (identityUserId is null) return Unauthorized();

            var doctor = await _context.Doctors
                .FirstOrDefaultAsync(d => d.IdentityUserId == identityUserId);

            if (doctor is null) return NotFound(new { message = "Médico não encontrado." });

            var patientIds = await _context.Appointments
                .Where(a => a.DoctorId == doctor.Id)
                .Select(a => a.PatientId)
                .Distinct()
                .ToListAsync();

            var patients = await _context.Patients
                .Where(p => patientIds.Contains(p.Id))
                .Select(p => new
                {
                    p.Id,
                    p.Name
                })
                .ToListAsync();

            return Ok(patients);
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetMe()
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (identityUserId is null) return Unauthorized();

            var doctor = await _context.Doctors
                .FirstOrDefaultAsync(d => d.IdentityUserId == identityUserId);

            if (doctor is null) return NotFound(new { message = "Médico não encontrado." });

            return Ok(new
            {
                doctor.Id,
                doctor.Name,
                doctor.Email,
                doctor.PhoneNumber,
                doctor.BirthDate,
                doctor.CEP,
                doctor.ProfilePictureUrl,
                Speciality = doctor.Speciality.ToString()
            });
        }

        [HttpPut("me")]
        public async Task<IActionResult> UpdateMe([FromBody] UpdateProfileRequest request)
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (identityUserId is null) return Unauthorized();

            var doctor = await _context.Doctors
                .FirstOrDefaultAsync(d => d.IdentityUserId == identityUserId);

            if (doctor is null) return NotFound(new { message = "Médico não encontrado." });

            if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.PhoneNumber) || string.IsNullOrWhiteSpace(request.CEP))
                return BadRequest(new { message = "Nome, telefone e CEP são obrigatórios." });

            doctor.UpdateProfile(request.Name, request.PhoneNumber, request.CEP, request.BirthDate);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                doctor.Id,
                doctor.Name,
                doctor.Email,
                doctor.PhoneNumber,
                doctor.BirthDate,
                doctor.CEP,
                doctor.ProfilePictureUrl,
                Speciality = doctor.Speciality.ToString()
            });
        }

        [HttpPost("me/photo")]
        public async Task<IActionResult> UploadPhoto(IFormFile file)
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (identityUserId is null) return Unauthorized();

            var doctor = await _context.Doctors
                .FirstOrDefaultAsync(d => d.IdentityUserId == identityUserId);

            if (doctor is null) return NotFound(new { message = "Médico não encontrado." });

            if (file is null || file.Length == 0)
                return BadRequest(new { message = "Selecione um arquivo de imagem." });

            if (file.Length > MaxPhotoSizeBytes)
                return BadRequest(new { message = "A imagem deve ter no máximo 3 MB." });

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedPhotoExtensions.Contains(extension))
                return BadRequest(new { message = "Formato inválido. Use JPG, PNG ou WEBP." });

            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "profile-pictures");
            Directory.CreateDirectory(uploadsFolder);

            if (!string.IsNullOrWhiteSpace(doctor.ProfilePictureUrl))
            {
                var previousLocalPath = GetLocalPathFromUrl(doctor.ProfilePictureUrl);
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
            doctor.SetProfilePicture(publicUrl);
            await _context.SaveChangesAsync();

            return Ok(new { profilePictureUrl = publicUrl });
        }

        [HttpDelete("me/photo")]
        public async Task<IActionResult> DeletePhoto()
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (identityUserId is null) return Unauthorized();

            var doctor = await _context.Doctors
                .FirstOrDefaultAsync(d => d.IdentityUserId == identityUserId);

            if (doctor is null) return NotFound(new { message = "Médico não encontrado." });

            if (!string.IsNullOrWhiteSpace(doctor.ProfilePictureUrl))
            {
                var localPath = GetLocalPathFromUrl(doctor.ProfilePictureUrl);
                if (localPath is not null && System.IO.File.Exists(localPath))
                    System.IO.File.Delete(localPath);
            }

            doctor.SetProfilePicture(null);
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
    }

    public record DoctorCancelRequest(string Reason);
    public record CompleteAppointmentRequest(string Observations);
}