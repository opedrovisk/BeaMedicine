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

        public string Observations { get; private set; }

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
            Status = AppointmentStatus.PendingDoctorApproval;
        }

        public void Confirm()
        {
            Status = AppointmentStatus.Confirmed;
        }

        public void Cancel()
        {
            Status = AppointmentStatus.Cancelled;
        }

        public void Complete(string observations = null)
        {
            Status = AppointmentStatus.Completed;
            Observations = observations;
        }

        public void MarkNoShow()
        {
            Status = AppointmentStatus.NoShow;
        }

        public void RequestReschedule()
        {
            Status = AppointmentStatus.RescheduleRequested;
        }

    }
}