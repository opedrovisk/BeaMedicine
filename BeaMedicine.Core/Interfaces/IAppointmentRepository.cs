using BeaMedicine.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BeaMedicine.Core.Interfaces
{
    public interface IAppointmentRepository : IRepository<Entities.Appointment>
    {
        Task<IEnumerable<Appointment>> GetByDoctorAsync(Guid doctorId);
        Task<IEnumerable<Appointment>> GetByPatientAsync(Guid patientId);
    }
}
