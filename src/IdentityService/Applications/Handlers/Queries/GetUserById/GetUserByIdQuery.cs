using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Queries;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Queries.GetUserById;

/// <summary>
///     Query to retrieve a user by identifier.
/// </summary>
public sealed record GetUserByIdQuery(Guid UserId) : IQuery<UserResponse>;