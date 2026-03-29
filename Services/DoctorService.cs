using DoctorService.Data;
using DoctorService.Models;
using DoctorService.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DoctorService.Services
{
    public class DoctorService(DoctorDbContext context) : IDoctorService
    {
        private readonly DoctorDbContext _context = context;

        public async Task<List<Doctor>> GetAllAsync()
        {
            return await _context.Doctors.ToListAsync();
        }

        public async Task<Doctor> AddAsync(Doctor doctor)
        {
            // Basic validation (you can expand later)
            if (string.IsNullOrWhiteSpace(doctor.Name))
                throw new Exception("Doctor name is required");

            _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync();

            return doctor;
        }

        public async Task<bool> IsDoctorExist(int doctorId)
        {
            if (doctorId <= 0)
                return false;

            return await _context.Doctors
                .AnyAsync(d => d.Id == doctorId);
        }
    }
}
