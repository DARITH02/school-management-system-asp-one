using School.Application.Parents.DTOs;

using School.Domain.Parent;
namespace School.Application.Parents.Interfaces;
public interface IParentRepository
{
    void Create(Parent parent);
    IQueryable<Parent> GetAll();
    Parent? GetById(int id);
    
    void Update(Parent parent);
    void Delete(int id);

}