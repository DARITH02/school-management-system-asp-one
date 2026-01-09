using Microsoft.EntityFrameworkCore;
using School.Application.Users.Dtos;
using School.Application.Users.Interfaces;
using School.Domain.Entities;
using School.Infrastructure.Data;

namespace School.Infrastructure.Repositories;

public class UserRepository:IUserRepository
{
    private readonly SchoolDbContext _dbContext;

    public UserRepository(SchoolDbContext dbContext)
    {   
        _dbContext = dbContext;
    }

    public async Task AddAsync(User user)
    {
            await _dbContext.Users.AddAsync(user);
            await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
      
            var user = await _dbContext.Users.FindAsync(id);
            if (user == null) return;

            _dbContext.Users.Remove(user);
            await _dbContext.SaveChangesAsync();
            
    }

    public async Task<List<User>> GetAllAsync()
    {
        return await _dbContext.Users.ToListAsync();
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _dbContext.Users.FindAsync(id);
    }


    public async Task UpdateAsync(User user)
    {
        _dbContext.Users.Update(user);
        await _dbContext.SaveChangesAsync();
    }
}