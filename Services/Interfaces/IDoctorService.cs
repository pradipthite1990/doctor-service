using DoctorService.Models;

namespace DoctorService.Services.Interfaces
{
    public interface IDoctorService
    {
        Task<List<Doctor>> GetAllAsync();
        Task<Doctor> AddAsync(Doctor doctor);

        Task<bool> IsDoctorExist(int doctorId);
    }
}
