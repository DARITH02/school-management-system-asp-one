using School.Domain.Common;

namespace School.Infrastructure
{
    public class Student : BaseEntity
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int ClassId { get; set; }
        public string ClassName { get; set; } = string.Empty; // optional
    }
}
