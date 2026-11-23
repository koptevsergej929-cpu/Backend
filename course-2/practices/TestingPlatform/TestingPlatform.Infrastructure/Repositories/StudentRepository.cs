using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Infrastructure.Data;
using TestingPlatform.Infrastructure.Exceptions;
using TestingPlatform.Models;

namespace TestingPlatform.Infrastructure.Repositories
{
    public class StudentRepository(AppDbContext appDbContext, IMapper mapper) : IStudentRepository
    {
        public async Task<IEnumerable<StudentDto>> GetAllAsync()
        {
            var students = await appDbContext.Students
                .Include(s => s.User)
                .ToListAsync();
            return mapper.Map<IEnumerable<StudentDto>>(students);
        }

        public async Task<StudentDto> GetByIdAsync(int id)
        {
            var student = await appDbContext.Students
                .Include(s => s.User)
                .AsNoTracking()
                .FirstOrDefaultAsync(student => student.Id == id);

            if (student == null) throw new EntityNotFoundException("Студент не найден.");

            return mapper.Map<StudentDto>(student);
        }

        public async Task<int> CreateAsync(StudentDto studentDto)
        {
            var student = mapper.Map<Student>(studentDto);

            await appDbContext.Students.AddAsync(student);
            await appDbContext.SaveChangesAsync();

            return student.Id;
        }

        public async Task UpdateAsync(StudentDto studentDto)
        {
            var student = await appDbContext.Students.FirstOrDefaultAsync(s => s.Id == studentDto.Id);

            if (student == null) throw new Exception("Студент не найден.");

            student.Phone = studentDto.Phone;
            student.VkProfileLink = studentDto.VkProfileLink;
            // (По желанию: маппинг остальных полей)

            await appDbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var student = await appDbContext.Students
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null) throw new Exception("Студент не найден.");

            // Удаляем связанного User (каскадно удалится и Student)
            if (student.User != null)
                appDbContext.Users.Remove(student.User);
            else
                appDbContext.Students.Remove(student);

            await appDbContext.SaveChangesAsync();
        }
    }
}
