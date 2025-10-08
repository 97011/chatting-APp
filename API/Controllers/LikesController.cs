using System;
using API.Entities;
using API.Extensions;
using API.Helpers;
using API.Interfaces;
using Microsoft.AspNetCore.Mvc;
namespace API.Controllers;

public class LikesController(IUnitOfWork uow) : BaseApiController
{
    [HttpPost("{targetMemberId}")]
    public async Task<ActionResult> Togglelike(string targetMemberId)
    {
        var sourceMemberId = User.GetMemberId();
        if (sourceMemberId == targetMemberId) return BadRequest("You Cannot like yourself");
        var exisitingLike = await uow.LikesRespository.GetMemberLike(sourceMemberId, targetMemberId);
        if (exisitingLike == null)
        {
            var like = new MemberLike
            {
                SourceMemberId = sourceMemberId,
                TargetMemberId = targetMemberId
            };
            uow.LikesRespository.AddLike(like);
        }
        else
        {
            uow.LikesRespository.DeleteLike(exisitingLike);
        }
        if (await uow.Complete()) return Ok();
        return BadRequest("Failed to Update Like");
    }
    [HttpGet("list")]
    public async Task<ActionResult<IReadOnlyList<string>>> GetCurrentMemberLikeIds()
    {
        return Ok(await uow.LikesRespository.GetCurrentMemberLikeIds(User.GetMemberId()));
    }
    [HttpGet]
    public async Task<ActionResult<PaginatedResult<Member>>> GetMemberLikes([FromQuery] LikesParams likesParams)
    {
        likesParams.MemberId = User.GetMemberId();
        var memebrs = await uow.LikesRespository.GetMemberLikes(likesParams);
        return Ok(memebrs);
    }

}