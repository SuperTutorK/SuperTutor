using Domain.Enums;

namespace Domain.Entities;

public class Admin : User
{
    public override UserRoleType UserRoleType { get; } = UserRoleType.Admin;
}