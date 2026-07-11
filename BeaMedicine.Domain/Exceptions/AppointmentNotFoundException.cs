using System;
using System.Collections.Generic;
using System.Text;

namespace BeaMedicine.Domain.Exceptions
{
    public class AppointmentNotFoundException : Exception
    {
        public AppointmentNotFoundException(Guid appointmentId)
            : base($"Consulta com id '{appointmentId}' não encontrada.")
        {
        }
    }
}
