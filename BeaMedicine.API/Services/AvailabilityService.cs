using BeaMedicine.Domain.Entities;
using BeaMedicine.Domain.Enums;
using BeaMedicine.Domain.Internal;
using BeaMedicine.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BeaMedicine.API.Services
{
    public record SlotInfo(
        DateTime StartUtc,
        string Status,
        Guid? AppointmentId,
        Guid? PatientId,
        string? AppointmentStatus,
        bool CheckedIn,
        Guid? BlockId,
        string? BlockReason);

    /// <summary>
    /// Calcula os horários de uma médica: agenda semanal, bloqueios e consultas já marcadas.
    /// Status do horário: Free, Booked, Blocked ou Unavailable (passado / fora do prazo para a paciente).
    /// </summary>
    public class AvailabilityService
    {
        private static readonly AppointmentStatus[] ActiveStatuses =
        {
            AppointmentStatus.PendingRecepcionistReview,
            AppointmentStatus.PendingDoctorApproval,
            AppointmentStatus.RescheduleRequested,
            AppointmentStatus.Confirmed
        };

        private readonly AppDbContext _context;

        public AvailabilityService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<SlotInfo>> GetDayAsync(Guid doctorId, DateOnly localDate, bool forStaff, Guid? ignoreAppointmentId = null)
        {
            var interval = TimeSpan.FromMinutes(BeaMedicineConstants.DefaultSlotIntervalMinutes);
            var dayOfWeek = localDate.DayOfWeek;

            var ranges = await _context.DoctorSchedules
                .Where(s => s.DoctorId == doctorId && s.DayOfWeek == dayOfWeek)
                .OrderBy(s => s.StartTime)
                .ToListAsync();

            var slots = new List<SlotInfo>();
            if (ranges.Count == 0)
                return slots;

            var dayStartLocal = localDate.ToDateTime(TimeOnly.MinValue);
            var dayStartUtc = ClinicTime.ToUtc(dayStartLocal);
            var dayEndUtc = ClinicTime.ToUtc(dayStartLocal.AddDays(1));
            var from = dayStartUtc - interval;
            var to = dayEndUtc + interval;

            var blocks = await _context.ScheduleBlocks
                .Where(b => b.DoctorId == doctorId && b.StartUtc < dayEndUtc && b.EndUtc > dayStartUtc)
                .ToListAsync();

            var loaded = await _context.Appointments
                .Where(a => a.DoctorId == doctorId
                    && ((a.AppointmentDate > from && a.AppointmentDate < to)
                        || (a.OriginalAppointmentDate != null && a.OriginalAppointmentDate > from && a.OriginalAppointmentDate < to)))
                .ToListAsync();

            // Uma consulta com reagendamento pendente ocupa a data nova e também a original,
            // para a original não ser tomada por outra paciente enquanto a médica decide.
            var held = new List<(Appointment Appointment, DateTime Date)>();
            foreach (var a in loaded)
            {
                if (!ActiveStatuses.Contains(a.Status) || a.Id == ignoreAppointmentId)
                    continue;

                held.Add((a, a.AppointmentDate));

                if (a.Status == AppointmentStatus.RescheduleRequested && a.OriginalAppointmentDate.HasValue)
                    held.Add((a, a.OriginalAppointmentDate.Value));
            }

            var now = DateTime.UtcNow;
            var minStart = forStaff ? now : now.AddHours(BeaMedicineConstants.MinBookingLeadTimeHours);
            var maxStart = forStaff ? DateTime.MaxValue : now.AddDays(BeaMedicineConstants.MaxBookingWindowDays);
            var seen = new HashSet<DateTime>();

            foreach (var range in ranges)
            {
                for (var t = range.StartTime; t + interval <= range.EndTime; t += interval)
                {
                    var startUtc = ClinicTime.ToUtc(dayStartLocal + t);
                    if (!seen.Add(startUtc))
                        continue;

                    var endUtc = startUtc + interval;
                    var appointment = held.FirstOrDefault(h => h.Date > startUtc - interval && h.Date < endUtc).Appointment;
                    var block = blocks.FirstOrDefault(b => b.StartUtc < endUtc && b.EndUtc > startUtc);

                    if (appointment is not null)
                    {
                        slots.Add(new SlotInfo(startUtc, "Booked", appointment.Id, appointment.PatientId,
                            appointment.Status.ToString(), appointment.CheckedInAtUtc.HasValue, null, null));
                    }
                    else if (block is not null)
                    {
                        slots.Add(new SlotInfo(startUtc, "Blocked", null, null, null, false, block.Id, block.Reason));
                    }
                    else if (startUtc < minStart || startUtc > maxStart)
                    {
                        slots.Add(new SlotInfo(startUtc, "Unavailable", null, null, null, false, null, null));
                    }
                    else
                    {
                        slots.Add(new SlotInfo(startUtc, "Free", null, null, null, false, null, null));
                    }
                }
            }

            return slots.OrderBy(s => s.StartUtc).ToList();
        }

        /// <summary>Retorna null se o horário puder ser usado; senão, a mensagem de erro.</summary>
        public async Task<string?> ValidateAsync(Guid doctorId, DateTime startUtc, bool forStaff, Guid? ignoreAppointmentId = null)
        {
            startUtc = ClinicTime.EnsureUtc(startUtc);
            var localDate = DateOnly.FromDateTime(ClinicTime.ToLocal(startUtc));

            var slots = await GetDayAsync(doctorId, localDate, forStaff, ignoreAppointmentId);
            var slot = slots.FirstOrDefault(s => Math.Abs((s.StartUtc - startUtc).TotalSeconds) < 1);

            return slot?.Status switch
            {
                null => "Esse horário não faz parte da agenda da médica.",
                "Free" => null,
                "Booked" => "Esse horário já está ocupado.",
                "Blocked" => "Esse horário está bloqueado.",
                _ => "Esse horário não está disponível para agendamento."
            };
        }
    }
}
