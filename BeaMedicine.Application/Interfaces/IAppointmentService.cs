using BeaMedicine.Application.DTOs;
using BeaMedicine.Application.Services;

namespace BeaMedicine.Application.Interfaces
{
    public interface IAppointmentService
    {
        Task<Guid> RequestAppointmentAsync(AppointmentDto dto);

        Task ConfirmAppointmentAsync(Guid appointmentId);

        Task CancelAppointmentAsync(Guid appointmentId);

        Task CompleteAppointmentAsync(Guid appointmentId);

        Task<IEnumerable<AppointmentDto>> GetByDoctorAsync(Guid doctorId);

        Task<IEnumerable<AppointmentDto>> GetByPatientAsync(Guid patientId);

    }
}
