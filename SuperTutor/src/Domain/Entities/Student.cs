using Domain.Enums;

namespace Domain.Entities;

public class Student : ReadOnlyUser
{
    public override UserRoleType UserRoleType { get; } = UserRoleType.Student;
}