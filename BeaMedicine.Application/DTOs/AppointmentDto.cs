using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace BeaMedicine.Application.DTOs
{
    public class AppointmentDto
    {
        public Guid Id { get; set; }

        public Guid PatientId { get; set; }

        public Guid DoctorId { get; set; }

        public DateTime AppointmentDate { get; set; }

        public string Description { get; set; }

        public string Status { get; set; }

        public string? CancellationReason { get; set; }

        public DateTime? OriginalAppointmentDate { get; set; }

    }

}
