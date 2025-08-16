using Domain.Enums;

namespace Domain.Entities;

public class ContentManagerTeacher : Teacher
{
    public override UserRoleType UserRoleType { get; } = UserRoleType.ContentManagerTeacher;
}