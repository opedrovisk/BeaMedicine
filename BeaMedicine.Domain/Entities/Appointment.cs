using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using BeaMedicine.Domain.Enums;

namespace BeaMedicine.Domain.Entities
{
    public class Appointment
    {

        public Guid Id { get; private set; }

        public Guid PatientId { get; private set; }

        public Guid DoctorId { get; private set; }

        public DateTime AppointmentDate { get; private set; }

        public string Description { get; private set; }

        public AppointmentStatus Status { get; private set; }

        public string? Observations { get; private set; }

        public string? CancellationReason { get; private set; }

        public DateTime? CheckedInAtUtc { get; private set; }

        public DateTime? ReportReleasedAtUtc { get; private set; }

        /// <summary>Data marcada antes de um pedido de reagendamento de consulta confirmada.</summary>
        public DateTime? OriginalAppointmentDate { get; private set; }

        /// <summary>Só consultas ainda em andamento podem ser canceladas.</summary>
        public bool CanBeCancelled =>
            Status == AppointmentStatus.PendingRecepcionistReview
            || Status == AppointmentStatus.PendingDoctorApproval
            || Status == AppointmentStatus.RescheduleRequested
            || Status == AppointmentStatus.Confirmed;

        protected Appointment() { }

        public Appointment(
            Guid patientId,
            Guid doctorId,
            DateTime appointmentDate,
            string description)
        {
            Id = Guid.NewGuid();
            PatientId = patientId;
            DoctorId = doctorId;
            AppointmentDate = appointmentDate;
            Description = description;
            Status = AppointmentStatus.PendingRecepcionistReview;
        }

        public void ApproveByRecepcionist()
        {
            Status = AppointmentStatus.PendingDoctorApproval;
        }

        public void CheckIn()
        {
            CheckedInAtUtc = DateTime.UtcNow;
        }

        public void ReleaseReport()
        {
            ReportReleasedAtUtc = DateTime.UtcNow;
        }

        public void Confirm()
        {
            OriginalAppointmentDate = null;
            Status = AppointmentStatus.Confirmed;
        }

        public void Cancel(string? reason = null)
        {
            if (!CanBeCancelled)
                throw new InvalidOperationException("Esta consulta não pode ser cancelada.");

            OriginalAppointmentDate = null;
            Status = AppointmentStatus.Cancelled;
            CancellationReason = reason;
        }

        public void UpdateObservations(string observations)
        {
            Observations = observations;
        }

        public void Complete(string? observations = null)
        {
            Status = AppointmentStatus.Completed;
            Observations = observations;
        }

        public void MarkNoShow()
        {
            Status = AppointmentStatus.NoShow;
        }

        /// <summary>
        /// Consulta confirmada: guarda a data original e aguarda a médica aceitar a nova.
        /// Consulta ainda pendente: ninguém aprovou nada, então só troca a data.
        /// </summary>
        public void RequestReschedule(DateTime newDate)
        {
            if (Status == AppointmentStatus.Confirmed)
            {
                OriginalAppointmentDate = AppointmentDate;
                Status = AppointmentStatus.RescheduleRequested;
            }

            AppointmentDate = newDate;
        }

        /// <summary>Recusa a nova data e volta para a data original, ainda confirmada.</summary>
        public void KeepOriginalDate()
        {
            if (Status != AppointmentStatus.RescheduleRequested || !OriginalAppointmentDate.HasValue)
                throw new InvalidOperationException("Não há data original para manter.");

            AppointmentDate = OriginalAppointmentDate.Value;
            OriginalAppointmentDate = null;
            Status = AppointmentStatus.Confirmed;
        }

    }
}