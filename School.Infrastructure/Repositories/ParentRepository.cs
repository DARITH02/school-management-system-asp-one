using School.Application.Parents.DTOs;
using School.Application.Parents.Interfaces;
using School.Domain.Parent;
using School.Infrastructure.Data;

public class ParentRepository : IParentRepository
{
    private readonly SchoolDbContext _context;

    public ParentRepository(SchoolDbContext context)
    {
        _context = context;
    }

    public void Create(Parent parent)
    {
        // Set creation timestamp (if not already set in BaseEntity)
        parent.Created = DateTime.UtcNow;

        _context.Parents.Add(parent);
        _context.SaveChanges();
    }

    public IQueryable<Parent> GetAll()
    {
        return _context.Parents;
    }

    public Parent GetById(int id) => _context.Parents.Find(id);

    public void Update(Parent parent)
    {

        var existing = _context.Parents.Find(parent.Id);

        if (existing == null) throw new Exception("Parent not found");

        existing.Name = parent.Name;
        existing.Address = parent.Address;
        existing.Email = parent.Email;
        existing.Phone = parent.Phone;
        existing.Updated = DateTime.UtcNow;
        _context.SaveChanges();

    }

    public void Delete(int id)
    {
        var parent = _context.Parents.Find(id);
        if (parent == null) throw new Exception("Parent not found");
        
        _context.Parents.Remove(GetById(id)); 
        _context.SaveChanges();
    } 
    
    
}