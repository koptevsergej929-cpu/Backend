using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Infrastructure.Data;
using TestingPlatform.Infrastructure.Exceptions;
using TestingPlatform.Models;

namespace TestingPlatform.Infrastructure.Repositories;

public class UserRepository(AppDbContext appDbContext, IMapper mapper) : IUserRepository
{
    public async Task<IEnumerable<UserDto>> GetAllAsync()
    {
        var users = await appDbContext.Users
            .AsNoTracking()
            .ToListAsync();

        return mapper.Map<IEnumerable<UserDto>>(users);
    }

    public async Task<UserDto> GetByIdAsync(int id)
    {
        var user = await appDbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user is null)
            throw new EntityNotFoundException("Пользователь не найден.");

        return mapper.Map<UserDto>(user);
    }

    public async Task<int> CreateAsync(UserDto userDto)
    {
        var user = mapper.Map<User>(userDto);

        user.FirstName = userDto.FirstName;
        user.LastName = userDto.LastName;
        user.MiddleName = userDto.MiddleName;

        // ХЭШИРУЕМ ПАРОЛЬ:
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(userDto.Password);

        await appDbContext.Users.AddAsync(user);
        await appDbContext.SaveChangesAsync();

        return user.Id;
    }

    public async Task UpdateAsync(UserDto userDto)
    {
        var user = await appDbContext.Users.FirstOrDefaultAsync(u => u.Id == userDto.Id);

        if (user is null)
            throw new EntityNotFoundException("Пользователь не найден.");

        // Проверка на уникальность логина (если логин изменился)
        if (user.Login != userDto.Login && await appDbContext.Users.AnyAsync(u => u.Login == userDto.Login))
            throw new EntityNotFoundException($"Пользователь с логином {userDto.Login} уже существует.");

        user.FirstName = userDto.FirstName;
        user.LastName = userDto.LastName;
        user.MiddleName = userDto.MiddleName;
        user.Email = userDto.Email;
        user.Role = userDto.Role;
        // Пароль обычно не меняют в общем методе Update, для этого делают отдельный эндпоинт

        await appDbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var user = await appDbContext.Users.FirstOrDefaultAsync(u => u.Id == id);

        if (user is null)
            throw new EntityNotFoundException("Пользователь не найден.");

        appDbContext.Users.Remove(user);
        await appDbContext.SaveChangesAsync();
    }
}