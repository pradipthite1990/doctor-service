using DoctorService.Models;
using DoctorService.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoctorService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorController : Controller
    {
        private readonly IDoctorService _service;

        public DoctorController(IDoctorService service)
        {
            _service = service;
        }

        // GET: api/doctor
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var doctors = await _service.GetAllAsync();
            return Ok(doctors);
        }

        // POST: api/doctor
        [HttpPost]
        public async Task<IActionResult> Add(Doctor doctor)
        {
            var created = await _service.AddAsync(doctor);
            return Ok(created);
        }

        [HttpGet("isExist/{doctorId}")]
        public async Task<IActionResult> IsDoctorExist(int doctorId)
        {
            // 1. Validate input
            if (doctorId <= 0)
                return BadRequest("Invalid doctorId");

            // 2. Check DB
            var exists = await _service.IsDoctorExist(doctorId);               

            // 3. Return result
            return Ok(new
            {
                isExist = exists
            });
        }
    }
}
