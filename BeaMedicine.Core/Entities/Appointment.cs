using System;
using System.Collections.Generic;
using System.Text;

namespace BeaMedicine.Core.Entities
{
    public class Appointment
    {

        public int MyProperty { get; set; }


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
