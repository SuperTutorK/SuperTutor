using Microsoft.AspNetCore.Identity;

namespace Domain.Enums;

public class UserRole : IdentityRole<Guid>
{
    public UserRoleType UserRoleType {get; init;}
}

public enum UserRoleType
{
    Teacher,
    ContentManagerTeacher,
    Admin,
    Student,
    StudentParent
}