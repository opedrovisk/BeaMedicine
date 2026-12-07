using System;

namespace BeaMedicine.Domain.Entities
{
    /// <summary>Período em que a médica não atende (folga, congresso, feriado...). Datas em UTC.</summary>
    public class ScheduleBlock
    {
        public Guid Id { get; private set; }

        public Guid DoctorId { get; private set; }

        public DateTime StartUtc { get; private set; }

        public DateTime EndUtc { get; private set; }

        public string Reason { get; private set; }

        protected ScheduleBlock() { }

        public ScheduleBlock(Guid doctorId, DateTime startUtc, DateTime endUtc, string reason)
        {
            Id = Guid.NewGuid();
            DoctorId = doctorId;
            StartUtc = startUtc;
            EndUtc = endUtc;
            Reason = reason;
        }
    }
}
