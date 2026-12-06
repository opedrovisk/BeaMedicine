using BeaMedicine.Application.DTOs;
using BeaMedicine.Application.Services;

namespace BeaMedicine.Application.Interfaces
{
    public interface IAppointmentService
    {
        Task<Guid> RequestAppointmentAsync(AppointmentDto dto);

        Task ConfirmAppointmentAsync(Guid appointmentId);

        Task CancelAppointmentAsync(Guid appointmentId, string? reason = null);

        Task RescheduleAppointmentAsync(Guid appointmentId, DateTime newDate);

        Task CompleteAppointmentAsync(Guid appointmentId, string? observations = null);

        Task<IEnumerable<AppointmentDto>> GetByDoctorAsync(Guid doctorId);

        Task<IEnumerable<AppointmentDto>> GetByPatientAsync(Guid patientId);

    }
}
