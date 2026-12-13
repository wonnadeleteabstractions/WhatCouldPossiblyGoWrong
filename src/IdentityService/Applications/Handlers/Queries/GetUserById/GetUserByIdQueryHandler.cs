using WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Queries.GetUserById;

/// <summary>
///     Handles <see cref="GetUserByIdQuery"/>.
/// </summary>
public sealed class GetUserByIdQueryHandler(
    IUserService userService)
    : IQueryHandler<GetUserByIdQuery, UserResponse>
{
    /// <inheritdoc />
    public async Task<UserResponse> Handle(
        GetUserByIdQuery request,
        CancellationToken cancellationToken)
    {
        return await userService.GetByIdAsync(
            request.UserId,
            cancellationToken);
    }
}