namespace CampusRouteLab.Models;

public record Student(Guid Id, string Name, string Email);
public record StudentGroup(string GroupName, List<Student> Students);