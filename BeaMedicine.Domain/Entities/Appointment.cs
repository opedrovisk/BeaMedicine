using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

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
            Status = AppointmentStatus.Requested;
        }

        public void Confirm()
        {
            Status = AppointmentStatus.Confirmed;
        }

        public void Cancel()
        {
            Status = AppointmentStatus.Cancelled;
        }

        public void Complete()
        {
            Status = AppointmentStatus.Completed;
        }

        public void MarkNoShow()
        {
            Status = AppointmentStatus.NoShow;
        }


        public enum AppointmentStatus
        {
            Requested = 1,
            Scheduled = 2,
            Confirmed = 3,
            Cancelled = 4,
            Completed = 5,
            NoShow = 6
        }

    }
}
