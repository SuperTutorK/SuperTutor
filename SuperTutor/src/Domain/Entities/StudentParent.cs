using Domain.Enums;

namespace Domain.Entities;

public class StudentParent : User
{
    public override UserRoleType UserRoleType { get; } = UserRoleType.StudentParent;
}