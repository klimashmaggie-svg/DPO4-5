using CampusRouteLab.Models;

namespace CampusRouteLab.Services;

public class StudentCatalogService : IStudentCatalogService
{
    private static readonly List<StudentGroup> _data = new()
    {
        new("CS-101", new() { new(Guid.Parse("11111111-1111-1111-1111-111111111111"), "Alice", "alice@campus.edu"),
                             new(Guid.Parse("22222222-2222-2222-2222-222222222222"), "Bob", "bob@campus.edu") }),
        new("MATH-202", new() { new(Guid.Parse("33333333-3333-3333-3333-333333333333"), "Charlie", "charlie@campus.edu") })
    };

    public List<StudentGroup> GetAllGroups() => _data;
    public StudentGroup? GetGroup(string groupName) => 
        _data.FirstOrDefault(g => g.GroupName.Equals(groupName, StringComparison.OrdinalIgnoreCase));
    public Student? GetStudent(string groupName, Guid id) => 
        GetGroup(groupName)?.Students.FirstOrDefault(s => s.Id == id);
}