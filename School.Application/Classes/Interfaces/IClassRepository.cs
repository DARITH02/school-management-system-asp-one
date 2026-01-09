using School.Application.Classes.DTOs;
using School.Domain.Entities;
using School.Domain.Teacher;

namespace School.Application.Classes.Interfaces;

public interface IClassRepository
{
    void Create(Class classs);
    IQueryable<Class> GetAll();
    
}