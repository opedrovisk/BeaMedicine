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
    [Route("api/doctor")]
    [Authorize(Roles = "Doctor")]
    public class DoctorController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DoctorController(AppDbContext context)
        {
            _context = context;
        }

        // GET api/doctor/appointments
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
                    Status = a.Status.ToString()
                })
                .ToListAsync();

            return Ok(appointments);
        }

        // GET api/doctor/appointments/pending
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
                         && a.Status == AppointmentStatus.PendingDoctorApproval)
                .OrderBy(a => a.AppointmentDate)
                .Select(a => new
                {
                    a.Id,
                    a.PatientId,
                    a.AppointmentDate,
                    a.Description,
                    Status = a.Status.ToString()
                })
                .ToListAsync();

            return Ok(appointments);
        }

        // PATCH api/doctor/appointments/{id}/confirm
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

            if (appointment.Status != AppointmentStatus.PendingDoctorApproval)
                return BadRequest(new { message = "Apenas consultas solicitadas podem ser confirmadas." });

            appointment.Confirm();
            await _context.SaveChangesAsync();

            return Ok(new { message = "Consulta confirmada." });
        }

        // PATCH api/doctor/appointments/{id}/cancel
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

            appointment.Cancel();
            await _context.SaveChangesAsync();

            return Ok(new { message = "Consulta cancelada.", reason = request.Reason });
        }

        // PATCH api/doctor/appointments/{id}/complete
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

            appointment.Complete();
            await _context.SaveChangesAsync();

            return Ok(new { message = "Consulta finalizada.", observations = request.Observations });
        }

        // GET api/doctor/patients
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
    }

    public record DoctorCancelRequest(string Reason);
    public record CompleteAppointmentRequest(string Observations);
}