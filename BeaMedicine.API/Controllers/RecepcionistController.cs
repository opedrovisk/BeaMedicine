using BeaMedicine.Domain.Entities;
using BeaMedicine.Domain.Enums;
using BeaMedicine.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BeaMedicine.API.Controllers
{
    [ApiController]
    [Route("api/recepcionist")]
    [Authorize(Roles = "Recepcionist")]
    public class RecepcionistController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RecepcionistController(AppDbContext context)
        {
            _context = context;
        }

        // GET api/recepcionist/appointments/pending
        [HttpGet("appointments/pending")]
        public async Task<IActionResult> GetPending()
        {
            var appointments = await _context.Appointments
                .Where(a => a.Status == AppointmentStatus.PendingDoctorApproval
                         || a.Status == AppointmentStatus.RescheduleRequested)
                .OrderBy(a => a.AppointmentDate)
                .Select(a => new
                {
                    a.Id,
                    a.PatientId,
                    a.DoctorId,
                    a.AppointmentDate,
                    a.Description,
                    Status = a.Status.ToString(),
                    a.CancellationReason
                })
                .ToListAsync();

            return Ok(appointments);
        }

        // GET api/recepcionist/appointments
        [HttpGet("appointments")]
        public async Task<IActionResult> GetAll()
        {
            var appointments = await _context.Appointments
                .OrderByDescending(a => a.AppointmentDate)
                .Select(a => new
                {
                    a.Id,
                    a.PatientId,
                    a.DoctorId,
                    a.AppointmentDate,
                    a.Description,
                    Status = a.Status.ToString(),
                    a.CancellationReason
                })
                .ToListAsync();

            return Ok(appointments);
        }

        // PATCH api/recepcionist/appointments/{id}/confirm
        [HttpPatch("appointments/{id:guid}/confirm")]
        public async Task<IActionResult> ConfirmAppointment(Guid id)
        {
            var appointment = await _context.Appointments.FindAsync(id);

            if (appointment is null)
                return NotFound(new { message = "Consulta não encontrada." });

            if (appointment.Status != AppointmentStatus.PendingDoctorApproval
                && appointment.Status != AppointmentStatus.RescheduleRequested)
                return BadRequest(new { message = "Apenas consultas solicitadas podem ser confirmadas." });

            appointment.Confirm();
            await _context.SaveChangesAsync();

            return Ok(new { message = "Consulta confirmada com sucesso." });
        }

        // PATCH api/recepcionist/appointments/{id}/cancel
        [HttpPatch("appointments/{id:guid}/cancel")]
        public async Task<IActionResult> CancelAppointment(Guid id, [FromBody] CancelRequest request)
        {
            var appointment = await _context.Appointments.FindAsync(id);

            if (appointment is null)
                return NotFound(new { message = "Consulta não encontrada." });

            if (appointment.Status == AppointmentStatus.Cancelled)
                return BadRequest(new { message = "Consulta já está cancelada." });

            var reason = request.Reason?.Trim();
            if (string.IsNullOrWhiteSpace(reason))
                return BadRequest(new { message = "Informe o motivo do cancelamento." });
            if (reason.Length > 500)
                return BadRequest(new { message = "O motivo deve ter no máximo 500 caracteres." });

            appointment.Cancel(reason);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Consulta cancelada.", reason });
        }

        // PATCH api/recepcionist/appointments/{id}/noshow
        [HttpPatch("appointments/{id:guid}/noshow")]
        public async Task<IActionResult> MarkNoShow(Guid id)
        {
            var appointment = await _context.Appointments.FindAsync(id);

            if (appointment is null)
                return NotFound(new { message = "Consulta não encontrada." });

            if (appointment.Status != AppointmentStatus.Confirmed)
                return BadRequest(new { message = "Apenas consultas confirmadas podem ser marcadas como falta." });

            appointment.MarkNoShow();
            await _context.SaveChangesAsync();

            return Ok(new { message = "Falta registrada." });
        }

        // GET api/recepcionist/doctors
        [HttpGet("doctors")]
        public async Task<IActionResult> GetDoctors()
        {
            var doctors = await _context.Doctors
                .OrderBy(d => d.Name)
                .Select(d => new
                {
                    d.Id,
                    d.Name,
                    d.Email,
                    d.PhoneNumber,
                    d.ProfilePictureUrl,
                    Speciality = d.Speciality.ToString()
                })
                .ToListAsync();

            return Ok(doctors);
        }

        // GET api/recepcionist/me
        [HttpGet("me")]
        public async Task<IActionResult> GetMe()
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (identityUserId is null) return Unauthorized();

            var recepcionist = await _context.Recepcionists
                .FirstOrDefaultAsync(r => r.IdentityUserId == identityUserId);

            if (recepcionist is null) return NotFound(new { message = "Recepcionista não encontrada." });

            return Ok(new
            {
                recepcionist.Id,
                recepcionist.Name,
                recepcionist.Email,
                recepcionist.PhoneNumber,
                recepcionist.BirthDate,
                recepcionist.CEP,
                recepcionist.ProfilePictureUrl
            });
        }

        // PUT api/recepcionist/me
        [HttpPut("me")]
        public async Task<IActionResult> UpdateMe([FromBody] UpdateProfileRequest request)
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (identityUserId is null) return Unauthorized();

            var recepcionist = await _context.Recepcionists
                .FirstOrDefaultAsync(r => r.IdentityUserId == identityUserId);

            if (recepcionist is null) return NotFound(new { message = "Recepcionista não encontrada." });

            if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.PhoneNumber) || string.IsNullOrWhiteSpace(request.CEP))
                return BadRequest(new { message = "Nome, telefone e CEP são obrigatórios." });

            recepcionist.UpdateProfile(request.Name, request.PhoneNumber, request.CEP, request.BirthDate);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                recepcionist.Id,
                recepcionist.Name,
                recepcionist.Email,
                recepcionist.PhoneNumber,
                recepcionist.BirthDate,
                recepcionist.CEP,
                recepcionist.ProfilePictureUrl
            });
        }

        [HttpGet("patients")]
        public async Task<IActionResult> GetPatients()
        {
            var patients = await _context.Patients
                .OrderBy(p => p.Name)
                .Select(p => new
                {
                    p.Id,
                    p.Name
                })
                .ToListAsync();

            return Ok(patients);
        }
    }

    public record CancelRequest(string Reason);
}