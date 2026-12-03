using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Lab6_SignalR.Models;

namespace Lab6_SignalR.Hubs
{
    public class StudentHub : Hub
    {
        private readonly AppDbContext _context;

        public StudentHub(AppDbContext context)
        {
            _context = context;
        }

        public async Task GetAllStudents()
        {
            var students = await _context.Students
                .AsNoTracking()
                .OrderBy(s => s.FullName)
                .ToListAsync();

            await Clients.Caller.SendAsync("ReceiveStudents", students);
        }

        public async Task AddStudent(Student student)
        {
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            await BroadcastStudents();
        }

        public async Task UpdateStudent(Student student)
        {
            var existing = await _context.Students.FindAsync(student.StudentId);
            if (existing != null)
            {
                existing.FullName = student.FullName;
                existing.Address = student.Address;
                existing.Phone = student.Phone;
                existing.BirthDate = student.BirthDate;
                existing.ScholarshipAmount = student.ScholarshipAmount;
                await _context.SaveChangesAsync();
            }
            await BroadcastStudents();
        }

        public async Task DeleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
            }
            await BroadcastStudents();
        }

        private async Task BroadcastStudents()
        {
            var students = await _context.Students
                .AsNoTracking()
                .OrderBy(s => s.FullName)
                .ToListAsync();

            await Clients.All.SendAsync("ReceiveStudents", students);
        }
    }
}