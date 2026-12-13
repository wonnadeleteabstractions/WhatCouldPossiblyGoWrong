using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.IdentityService.Domain.Aggregates;

namespace WhatCouldPossiblyGoWrong.IdentityService.Contracts.Mappers;

public static class UserMapper
{
    public static UserResponse ToResponse(this User user) =>
        new(
            user.Id.Value,
            user.Email.Value,
            user.IsEmailConfirmed,
            user.PhoneNumber.Value,
            user.IsPhoneNumberConfirmed,
            user.Role.Id ?? user.Role.ToString(),
            user.FirstName.Value,
            user.LastName.Value,
            user.Sex.Value,
            user.IsSubscribedToNotifications,
            user.BirthDate.Value,
            user.CreatedAt.Value);
}