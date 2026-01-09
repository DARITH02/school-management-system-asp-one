using School.Application.Classes.DTOs;
using School.Application.Classes.Interfaces;
using School.Domain.Entities;
using School.Infrastructure.Data;

namespace School.Infrastructure.Repositories;

public class ClassRepository:IClassRepository
{
    private readonly SchoolDbContext _dbContext;

    public ClassRepository(SchoolDbContext dbContext)
    {
        _dbContext = dbContext;
    }


    public void Create(Class dto)
    {
        _dbContext.Classes.Add(dto);
        _dbContext.SaveChanges();
    }


    public IQueryable<Class> GetAll()
    {
        return _dbContext.Classes;
    }
    
}