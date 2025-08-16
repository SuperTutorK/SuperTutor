using Domain.Enums;

namespace Domain.Entities;

public class Teacher : User
{
    public override UserRoleType UserRoleType { get; } = UserRoleType.Teacher;
}