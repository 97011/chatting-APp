using System;
using System.Security.Claims;
namespace API.Extensions;

public static class ClaimsPrinicaplExtentions
{
    public static string GetMemberId(this ClaimsPrincipal user)
    {
        return user.FindFirstValue(ClaimTypes.NameIdentifier) ??
        throw new InvalidOperationException("cannot get memberId from User");
    }
}