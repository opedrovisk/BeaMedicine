using BeaMedicine.API.Services;
using BeaMedicine.Domain.Entities;
using BeaMedicine.Domain.Enums;
using BeaMedicine.Domain.Internal;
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
        private readonly AvailabilityService _availability;
        private readonly AppointmentNotifier _notifier;

        public RecepcionistController(AppDbContext context, AvailabilityService availability, AppointmentNotifier notifier)
        {
            _context = context;
            _availability = availability;
            _notifier = notifier;
        }

        // GET api/recepcionist/appointments/pending
        [HttpGet("appointments/pending")]
        public async Task<IActionResult> GetPending()
        {
            var appointments = await _context.Appointments
                .Where(a => a.AppointmentDate > DateTime.UtcNow
                         && (a.Status == AppointmentStatus.PendingRecepcionistReview
                          || a.Status == AppointmentStatus.PendingDoctorApproval
                          || a.Status == AppointmentStatus.RescheduleRequested))
                .OrderBy(a => a.AppointmentDate)
                .Select(a => new
                {
                    a.Id,
                    a.PatientId,
                    a.DoctorId,
                    a.AppointmentDate,
                    a.Description,
                    Status = a.Status.ToString(),
                    a.CancellationReason,
                    a.Observations,
                    a.CheckedInAtUtc,
                    a.ReportReleasedAtUtc,
                    a.OriginalAppointmentDate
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
                    a.CancellationReason,
                    a.Observations,
                    a.CheckedInAtUtc,
                    a.ReportReleasedAtUtc,
                    a.OriginalAppointmentDate
                })
                .ToListAsync();

            return Ok(appointments);
        }

        // PATCH api/recepcionist/appointments/{id}/approve
        [HttpPatch("appointments/{id:guid}/approve")]
        public async Task<IActionResult> ApproveAppointment(Guid id)
        {
            var appointment = await _context.Appointments.FindAsync(id);

            if (appointment is null)
                return NotFound(new { message = "Consulta não encontrada." });

            if (appointment.Status != AppointmentStatus.PendingRecepcionistReview)
                return BadRequest(new { message = "Apenas solicitações em análise podem ser encaminhadas." });

            if (appointment.AppointmentDate <= DateTime.UtcNow)
                return BadRequest(new { message = "O horário desta solicitação já passou." });

            appointment.ApproveByRecepcionist();
            await _context.SaveChangesAsync();

            await _notifier.ApprovedByReceptionAsync(appointment);

            return Ok(new { message = "Solicitação encaminhada à médica." });
        }

        // PATCH api/recepcionist/appointments/{id}/confirm
        // Cobre a médica ausente: confirma uma solicitação que aguarda a médica ou aceita a nova data de um reagendamento.
        [HttpPatch("appointments/{id:guid}/confirm")]
        public async Task<IActionResult> ConfirmAppointment(Guid id)
        {
            var appointment = await _context.Appointments.FindAsync(id);

            if (appointment is null)
                return NotFound(new { message = "Consulta não encontrada." });

            if (appointment.Status != AppointmentStatus.PendingDoctorApproval
                && appointment.Status != AppointmentStatus.RescheduleRequested)
                return BadRequest(new { message = "Apenas consultas aguardando a médica podem ser confirmadas." });

            if (appointment.AppointmentDate <= DateTime.UtcNow)
                return BadRequest(new { message = "O horário desta solicitação já passou." });

            appointment.Confirm();
            await _context.SaveChangesAsync();

            await _notifier.ConfirmedAsync(appointment);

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

            if (!appointment.CanBeCancelled)
                return BadRequest(new { message = "Consultas concluídas ou com falta não podem ser canceladas." });

            var reason = request.Reason?.Trim();
            if (string.IsNullOrWhiteSpace(reason))
                return BadRequest(new { message = "Informe o motivo do cancelamento." });
            if (reason.Length > 500)
                return BadRequest(new { message = "O motivo deve ter no máximo 500 caracteres." });

            appointment.Cancel(reason);
            await _context.SaveChangesAsync();

            await _notifier.CancelledAsync(appointment, "Recepcionist", reason);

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

            if (appointment.CheckedInAtUtc.HasValue)
                return BadRequest(new { message = "A presença desta paciente já foi confirmada." });

            if (appointment.AppointmentDate > DateTime.UtcNow)
                return BadRequest(new { message = "A consulta ainda não aconteceu." });

            appointment.MarkNoShow();
            await _context.SaveChangesAsync();

            await _notifier.NoShowAsync(appointment);

            return Ok(new { message = "Falta registrada." });
        }

        // PATCH api/recepcionist/appointments/{id}/checkin
        [HttpPatch("appointments/{id:guid}/checkin")]
        public async Task<IActionResult> CheckIn(Guid id)
        {
            var appointment = await _context.Appointments.FindAsync(id);

            if (appointment is null)
                return NotFound(new { message = "Consulta não encontrada." });

            if (appointment.Status != AppointmentStatus.Confirmed)
                return BadRequest(new { message = "Apenas consultas confirmadas aceitam confirmação de presença." });

            if (appointment.CheckedInAtUtc.HasValue)
                return BadRequest(new { message = "A presença já foi confirmada." });

            var appointmentDay = DateOnly.FromDateTime(ClinicTime.ToLocal(appointment.AppointmentDate));
            if (appointmentDay != ClinicTime.TodayLocal())
                return BadRequest(new { message = "A presença só pode ser confirmada no dia da consulta." });

            appointment.CheckIn();
            await _context.SaveChangesAsync();

            await _notifier.CheckedInAsync(appointment);

            return Ok(new { message = "Presença confirmada." });
        }

        // PATCH api/recepcionist/appointments/{id}/release-report
        [HttpPatch("appointments/{id:guid}/release-report")]
        public async Task<IActionResult> ReleaseReport(Guid id)
        {
            var appointment = await _context.Appointments.FindAsync(id);

            if (appointment is null)
                return NotFound(new { message = "Consulta não encontrada." });

            if (appointment.Status != AppointmentStatus.Completed)
                return BadRequest(new { message = "O relatório só pode ser liberado para consultas finalizadas." });

            if (string.IsNullOrWhiteSpace(appointment.Observations))
                return BadRequest(new { message = "A médica não registrou observações nesta consulta." });

            if (appointment.ReportReleasedAtUtc.HasValue)
                return BadRequest(new { message = "O relatório já foi liberado." });

            appointment.ReleaseReport();
            await _context.SaveChangesAsync();

            await _notifier.ReportReleasedAsync(appointment);

            return Ok(new { message = "Relatório liberado para a paciente." });
        }

        // POST api/recepcionist/appointments
        [HttpPost("appointments")]
        public async Task<IActionResult> ScheduleForPatient([FromBody] ScheduleForPatientRequest request)
        {
            var patientExists = await _context.Patients.AnyAsync(p => p.Id == request.PatientId);
            if (!patientExists)
                return NotFound(new { message = "Paciente não encontrada." });

            var doctorExists = await _context.Doctors.AnyAsync(d => d.Id == request.DoctorId);
            if (!doctorExists)
                return NotFound(new { message = "Médica não encontrada." });

            var startUtc = ClinicTime.EnsureUtc(request.AppointmentDate);

            var slotError = await _availability.ValidateAsync(request.DoctorId, startUtc, forStaff: true);
            if (slotError is not null)
                return BadRequest(new { message = slotError });

            var description = string.IsNullOrWhiteSpace(request.Description)
                ? "Consulta agendada pela recepção"
                : request.Description.Trim();

            if (description.Length > 500)
                return BadRequest(new { message = "A descrição deve ter no máximo 500 caracteres." });

            var appointment = new Appointment(request.PatientId, request.DoctorId, startUtc, description);
            appointment.ApproveByRecepcionist();

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            await _notifier.ScheduledByReceptionAsync(appointment);

            return Ok(new { id = appointment.Id });
        }

        // GET api/recepcionist/doctors/{doctorId}/agenda?date=yyyy-MM-dd
        [HttpGet("doctors/{doctorId:guid}/agenda")]
        public async Task<IActionResult> GetAgenda(Guid doctorId, [FromQuery] string date)
        {
            if (!DateOnly.TryParseExact(date, "yyyy-MM-dd", out var day))
                return BadRequest(new { message = "Data inválida." });

            var slots = await _availability.GetDayAsync(doctorId, day, forStaff: true);

            return Ok(slots);
        }

        // GET api/recepcionist/doctors/{doctorId}/schedule
        [HttpGet("doctors/{doctorId:guid}/schedule")]
        public async Task<IActionResult> GetSchedule(Guid doctorId)
        {
            var entries = await _context.DoctorSchedules
                .Where(s => s.DoctorId == doctorId)
                .OrderBy(s => s.DayOfWeek).ThenBy(s => s.StartTime)
                .ToListAsync();

            return Ok(entries.Select(s => new
            {
                dayOfWeek = (int)s.DayOfWeek,
                startTime = s.StartTime.ToString(@"hh\:mm"),
                endTime = s.EndTime.ToString(@"hh\:mm")
            }));
        }

        // PUT api/recepcionist/doctors/{doctorId}/schedule
        [HttpPut("doctors/{doctorId:guid}/schedule")]
        public async Task<IActionResult> UpdateSchedule(Guid doctorId, [FromBody] List<ScheduleEntryRequest> entries)
        {
            var doctorExists = await _context.Doctors.AnyAsync(d => d.Id == doctorId);
            if (!doctorExists)
                return NotFound(new { message = "Médica não encontrada." });

            var parsed = new List<DoctorSchedule>();

            foreach (var entry in entries ?? new List<ScheduleEntryRequest>())
            {
                if (entry.DayOfWeek < 0 || entry.DayOfWeek > 6)
                    return BadRequest(new { message = "Dia da semana inválido." });

                if (!TimeSpan.TryParseExact(entry.StartTime, @"hh\:mm", null, out var start)
                    || !TimeSpan.TryParseExact(entry.EndTime, @"hh\:mm", null, out var end))
                    return BadRequest(new { message = "Use o formato HH:mm nos horários." });

                if (end <= start)
                    return BadRequest(new { message = "O horário final deve ser depois do inicial." });

                parsed.Add(new DoctorSchedule(doctorId, (DayOfWeek)entry.DayOfWeek, start, end));
            }

            foreach (var group in parsed.GroupBy(p => p.DayOfWeek))
            {
                var ordered = group.OrderBy(p => p.StartTime).ToList();
                for (var i = 1; i < ordered.Count; i++)
                {
                    if (ordered[i].StartTime < ordered[i - 1].EndTime)
                        return BadRequest(new { message = "Há faixas de horário sobrepostas no mesmo dia." });
                }
            }

            var existing = await _context.DoctorSchedules.Where(s => s.DoctorId == doctorId).ToListAsync();
            _context.DoctorSchedules.RemoveRange(existing);
            _context.DoctorSchedules.AddRange(parsed);
            await _context.SaveChangesAsync();

            // Avisa quando consultas futuras ficaram fora do novo horário semanal.
            var interval = TimeSpan.FromMinutes(BeaMedicineConstants.DefaultSlotIntervalMinutes);
            var futureAppointments = (await _context.Appointments
                .Where(a => a.DoctorId == doctorId && a.AppointmentDate > DateTime.UtcNow)
                .ToListAsync())
                .Where(a => a.Status == AppointmentStatus.PendingRecepcionistReview
                         || a.Status == AppointmentStatus.PendingDoctorApproval
                         || a.Status == AppointmentStatus.RescheduleRequested
                         || a.Status == AppointmentStatus.Confirmed)
                .ToList();

            var outsideSchedule = futureAppointments.Count(a =>
            {
                var local = ClinicTime.ToLocal(a.AppointmentDate);
                var time = local.TimeOfDay;
                return !parsed.Any(p => p.DayOfWeek == local.DayOfWeek && p.StartTime <= time && time + interval <= p.EndTime);
            });

            return Ok(new { outsideSchedule });
        }

        // GET api/recepcionist/doctors/{doctorId}/blocks
        [HttpGet("doctors/{doctorId:guid}/blocks")]
        public async Task<IActionResult> GetBlocks(Guid doctorId)
        {
            var now = DateTime.UtcNow;

            var blocks = await _context.ScheduleBlocks
                .Where(b => b.DoctorId == doctorId && b.EndUtc >= now)
                .OrderBy(b => b.StartUtc)
                .Select(b => new { b.Id, b.StartUtc, b.EndUtc, b.Reason })
                .ToListAsync();

            return Ok(blocks);
        }

        // POST api/recepcionist/doctors/{doctorId}/blocks
        [HttpPost("doctors/{doctorId:guid}/blocks")]
        public async Task<IActionResult> CreateBlock(Guid doctorId, [FromBody] CreateBlockRequest request)
        {
            var doctorExists = await _context.Doctors.AnyAsync(d => d.Id == doctorId);
            if (!doctorExists)
                return NotFound(new { message = "Médica não encontrada." });

            var start = ClinicTime.EnsureUtc(request.StartUtc);
            var end = ClinicTime.EnsureUtc(request.EndUtc);

            if (end <= start)
                return BadRequest(new { message = "O fim do bloqueio deve ser depois do início." });

            if (end <= DateTime.UtcNow)
                return BadRequest(new { message = "O bloqueio precisa estar no futuro." });

            var reason = request.Reason?.Trim();
            if (string.IsNullOrWhiteSpace(reason))
                return BadRequest(new { message = "Informe o motivo do bloqueio." });
            if (reason.Length > 200)
                return BadRequest(new { message = "O motivo deve ter no máximo 200 caracteres." });

            var candidates = await _context.Appointments
                .Where(a => a.DoctorId == doctorId && a.AppointmentDate < end && a.AppointmentDate >= start.AddMinutes(-BeaMedicineConstants.DefaultSlotIntervalMinutes))
                .ToListAsync();

            var conflicts = candidates.Count(a =>
                (a.Status == AppointmentStatus.PendingRecepcionistReview
                 || a.Status == AppointmentStatus.PendingDoctorApproval
                 || a.Status == AppointmentStatus.RescheduleRequested
                 || a.Status == AppointmentStatus.Confirmed)
                && a.AppointmentDate.AddMinutes(BeaMedicineConstants.DefaultSlotIntervalMinutes) > start);

            if (conflicts > 0)
                return BadRequest(new { message = $"Existem {conflicts} consulta(s) ativas nesse período. Cancele ou reagende antes de bloquear." });

            var block = new ScheduleBlock(doctorId, start, end, reason);
            _context.ScheduleBlocks.Add(block);
            await _context.SaveChangesAsync();

            return Ok(new { block.Id, block.StartUtc, block.EndUtc, block.Reason });
        }

        // DELETE api/recepcionist/blocks/{id}
        [HttpDelete("blocks/{id:guid}")]
        public async Task<IActionResult> DeleteBlock(Guid id)
        {
            var block = await _context.ScheduleBlocks.FindAsync(id);
            if (block is null)
                return NotFound(new { message = "Bloqueio não encontrado." });

            _context.ScheduleBlocks.Remove(block);
            await _context.SaveChangesAsync();

            return NoContent();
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

    public record ScheduleForPatientRequest(Guid PatientId, Guid DoctorId, DateTime AppointmentDate, string? Description);

    public record ScheduleEntryRequest(int DayOfWeek, string StartTime, string EndTime);

    public record CreateBlockRequest(DateTime StartUtc, DateTime EndUtc, string Reason);
}