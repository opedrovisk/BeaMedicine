using System;
using System.Collections.Generic;
using System.Text;

namespace BeaMedicine.Domain.Enums
{
    public enum AppointmentStatus
    {
        PendingDoctorApproval = 1,
        RescheduleRequested = 2,
        Confirmed = 3,
        Cancelled = 4,
        Completed = 5,
        NoShow = 6,
        PendingRecepcionistReview = 7
    }
}
