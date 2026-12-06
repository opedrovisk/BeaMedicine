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
                .Where(a => a.Status == AppointmentStatus.PendingDoctorApproval)
                .OrderBy(a => a.AppointmentDate)
                .Select(a => new
                {
                    a.Id,
                    a.PatientId,
                    a.DoctorId,
                    a.AppointmentDate,
                    a.Description,
                    Status = a.Status.ToString()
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
                    Status = a.Status.ToString()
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

            if (appointment.Status != AppointmentStatus.PendingDoctorApproval)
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

            appointment.Cancel();
            await _context.SaveChangesAsync();

            return Ok(new { message = "Consulta cancelada.", reason = request.Reason });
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
                .Select(d => new
                {
                    d.Id,
                    d.Name,
                    Speciality = d.Speciality.ToString()
                })
                .ToListAsync();

            return Ok(doctors);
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