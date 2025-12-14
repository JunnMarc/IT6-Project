using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IT6_Project.API.Data;
using IT6_Project.API.Models;

namespace IT6_Project.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        private readonly AttendanceDbContext _context;

        public AttendanceController(AttendanceDbContext context)
        {
            _context = context;
        }

        // GET: api/Attendance
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AttendanceRecord>>> GetAttendanceRecords([FromQuery] int? studentId, [FromQuery] int? classSessionId)
        {
            var query = _context.AttendanceRecords
                .Include(a => a.Student)
                .Include(a => a.ClassSession)
                .AsQueryable();

            if (studentId.HasValue)
            {
                query = query.Where(a => a.StudentId == studentId.Value);
            }

            if (classSessionId.HasValue)
            {
                query = query.Where(a => a.ClassSessionId == classSessionId.Value);
            }

            return await query.ToListAsync();
        }

        // GET: api/Attendance/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AttendanceRecord>> GetAttendanceRecord(int id)
        {
            var attendanceRecord = await _context.AttendanceRecords
                .Include(a => a.Student)
                .Include(a => a.ClassSession)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (attendanceRecord == null)
            {
                return NotFound();
            }

            return attendanceRecord;
        }

        // POST: api/Attendance
        [HttpPost]
        public async Task<ActionResult<AttendanceRecord>> PostAttendanceRecord([FromForm] AttendanceRecord attendanceRecord)
        {
            attendanceRecord.Timestamp = DateTime.UtcNow;
            _context.AttendanceRecords.Add(attendanceRecord);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetAttendanceRecord", new { id = attendanceRecord.Id }, attendanceRecord);
        }

        // PUT: api/Attendance/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAttendanceRecord(int id, [FromForm] AttendanceRecord attendanceRecord)
        {
            if (id != attendanceRecord.Id)
            {
                return BadRequest();
            }

            _context.Entry(attendanceRecord).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AttendanceRecordExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/Attendance/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAttendanceRecord(int id)
        {
            var attendanceRecord = await _context.AttendanceRecords.FindAsync(id);
            if (attendanceRecord == null)
            {
                return NotFound();
            }

            _context.AttendanceRecords.Remove(attendanceRecord);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool AttendanceRecordExists(int id)
        {
            return _context.AttendanceRecords.Any(e => e.Id == id);
        }
    }
}
