using BeaMedicine.Application.DTOs;
using BeaMedicine.Application.Interfaces;
using BeaMedicine.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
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
        private readonly IAppointmentService _appointmentService;
        private readonly AppDbContext _context;

        public PatientController(IAppointmentService appointmentService, AppDbContext context)
        {
            _appointmentService = appointmentService;
            _context = context;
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

            if (appointment.Status == Domain.Entities.Appointment.AppointmentStatus.Cancelled)
                return BadRequest(new { message = "Consulta já está cancelada." });

            await _appointmentService.CancelAppointmentAsync(id);

            return NoContent();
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
}