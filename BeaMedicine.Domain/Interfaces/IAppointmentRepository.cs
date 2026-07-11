using BeaMedicine.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BeaMedicine.Domain.Interfaces
{
    public interface IAppointmentRepository : IRepository<Entities.Appointment>
    {
        Task<IEnumerable<Appointment>> GetByDoctorAsync(Guid doctorId);
        Task<IEnumerable<Appointment>> GetByPatientAsync(Guid patientId);
    }
}
