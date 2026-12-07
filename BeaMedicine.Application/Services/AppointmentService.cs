using BeaMedicine.Application.DTOs;
using BeaMedicine.Application.Interfaces;
using BeaMedicine.Domain.Entities;
using BeaMedicine.Domain.Exceptions;
using BeaMedicine.Domain.Interfaces;

namespace BeaMedicine.Application.Services
{
    public class AppointmentService : IAppointmentService
    {

        private readonly IAppointmentRepository _repository;

        public AppointmentService(IAppointmentRepository repository)
        {
            _repository = repository;
        }

        public async Task<Guid> RequestAppointmentAsync(AppointmentDto dto)
            {
            var appointment = new Appointment(
                dto.PatientId,
                dto.DoctorId,
                dto.AppointmentDate,
                dto.Description
            );

            await _repository.AddAsync(appointment);

            return appointment.Id;
        }

        public async Task ConfirmAppointmentAsync(Guid appointmentId)
        {
            var appointment = await _repository.GetByIdAsync(appointmentId);

            if (appointment == null)
            {
                throw new AppointmentNotFoundException(appointmentId);
            }

            appointment.Confirm();

            await  _repository.UpdateAsync(appointment);
        }

        public async Task CancelAppointmentAsync(Guid appointmentId, string? reason = null)
        {
            var appointment = await _repository.GetByIdAsync(appointmentId);

            if (appointment == null)
            {
                throw new AppointmentNotFoundException(appointmentId);
            }

            appointment.Cancel(reason);

            await _repository.UpdateAsync(appointment);
        }

        public async Task RescheduleAppointmentAsync(Guid appointmentId, DateTime newDate)
        {
            var appointment = await _repository.GetByIdAsync(appointmentId);

            if (appointment == null)
            {
                throw new AppointmentNotFoundException(appointmentId);
            }

            appointment.RequestReschedule(newDate);

            await _repository.UpdateAsync(appointment);
        }

        public async Task CompleteAppointmentAsync(Guid appointmentId, string? observations = null) 
        { 
            var appointment = await _repository.GetByIdAsync(appointmentId);

            if (appointment == null)
            {
                throw new AppointmentNotFoundException(appointmentId);
            }

            appointment.Complete(observations);

            await _repository.UpdateAsync(appointment);
        }

        public async Task<IEnumerable<AppointmentDto>> GetByDoctorAsync(Guid doctorId)
        {
            var appointments = await _repository.GetByDoctorAsync(doctorId);

            return appointments.Select(a => new AppointmentDto
            {
                Id = a.Id,
                PatientId = a.PatientId,
                DoctorId = a.DoctorId,
                AppointmentDate = a.AppointmentDate,
                Description = a.Description,
                Status = a.Status.ToString(),
                CancellationReason = a.CancellationReason,
                OriginalAppointmentDate = a.OriginalAppointmentDate
            });
        }

        public async Task<IEnumerable<AppointmentDto>> GetByPatientAsync(Guid patientId)
        {
            var appointments = await _repository.GetByPatientAsync(patientId);
            return appointments.Select(a => new AppointmentDto
            {
                Id = a.Id,
                PatientId = a.PatientId,
                DoctorId = a.DoctorId,
                AppointmentDate = a.AppointmentDate,
                Description = a.Description,
                Status = a.Status.ToString(),
                CancellationReason = a.CancellationReason,
                OriginalAppointmentDate = a.OriginalAppointmentDate
            });
        }
    }
}
