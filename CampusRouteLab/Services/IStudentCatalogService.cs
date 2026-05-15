using CampusRouteLab.Models;

namespace CampusRouteLab.Services;

public interface IStudentCatalogService
{
    List<StudentGroup> GetAllGroups();
    StudentGroup? GetGroup(string groupName);
    Student? GetStudent(string groupName, Guid id);
}