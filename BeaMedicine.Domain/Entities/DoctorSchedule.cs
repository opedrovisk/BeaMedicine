using System;
using System.Collections.Generic;

namespace BeaMedicine.Domain.Entities
{
    /// <summary>
    /// Faixa de atendimento semanal de uma médica (horário local da clínica).
    /// Um dia pode ter mais de uma faixa (ex.: manhã e tarde).
    /// </summary>
    public class DoctorSchedule
    {
        public Guid Id { get; private set; }

        public Guid DoctorId { get; private set; }

        public DayOfWeek DayOfWeek { get; private set; }

        public TimeSpan StartTime { get; private set; }

        public TimeSpan EndTime { get; private set; }

        protected DoctorSchedule() { }

        public DoctorSchedule(Guid doctorId, DayOfWeek dayOfWeek, TimeSpan startTime, TimeSpan endTime)
        {
            Id = Guid.NewGuid();
            DoctorId = doctorId;
            DayOfWeek = dayOfWeek;
            StartTime = startTime;
            EndTime = endTime;
        }

        /// <summary>Agenda padrão: segunda a sexta, 08:00-12:00 e 14:00-18:00.</summary>
        public static IEnumerable<DoctorSchedule> CreateDefaults(Guid doctorId)
        {
            for (var day = DayOfWeek.Monday; day <= DayOfWeek.Friday; day++)
            {
                yield return new DoctorSchedule(doctorId, day, TimeSpan.FromHours(8), TimeSpan.FromHours(12));
                yield return new DoctorSchedule(doctorId, day, TimeSpan.FromHours(14), TimeSpan.FromHours(18));
            }
        }
    }
}
