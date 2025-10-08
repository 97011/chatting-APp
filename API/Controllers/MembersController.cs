using System.Security.Claims;
using API.DTOs;
using API.Entities;
using API.Extensions;
using API.Helpers;
using API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Authorize]
    public class MembersController(IUnitOfWork uow,
    IPhotoService photoService) : BaseApiController // here baseApiCOntroller means we are taking aapi from baseapicontroller.cs file 
    {
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<Member>>> GetMembers([FromQuery] MemberParams memberParams)//*use sync and await because request is bloaked until db return reponse 
        {
            memberParams.CurrentMemberId = User.GetMemberId();
            return Ok(await uow.MemberRespository.GetMembersAsync(memberParams));
        }
        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<Member>> GetMember(string id)
        {
            var member = await uow.MemberRespository.GetMemberByIdAsync(id);
            if (member == null) return NotFound();
            return member;
        }
        [HttpGet("{id}/photos")]
        public async Task<ActionResult<IReadOnlyList<Photo>>> GetMemberPhotos(string id)
        {
            return Ok(await uow.MemberRespository.GetPhotosForMemberAsync(id));
        }
        [HttpPut]
        public async Task<ActionResult> UpdateMember(MemberUpdateDto memberUpdateDto)
        {
            var memberId = User.GetMemberId();
            var member = await uow.MemberRespository.GetMemberForUpdate(memberId);
            if (member == null) return BadRequest("Could not get member");
            member.DisplayName = memberUpdateDto.DisplayName ?? member.DisplayName;
            member.Description = memberUpdateDto.Description ?? member.Description;
            member.City = memberUpdateDto.City ?? member.City;
            member.Country = memberUpdateDto.Country ?? member.Country;
            member.User.DisplayName = memberUpdateDto.DisplayName ?? member.User.DisplayName;
            //   memberRespository.Update(member);//optional if member not has been changed in user interface
            if (await uow.Complete()) return NoContent();
            return BadRequest("Failed to Update");
        }
        [HttpPost("add-photo")] //adding new end point httppost
        public async Task<ActionResult<Photo>> AddPhoto([FromForm] IFormFile file)
        {
            var member = await uow.MemberRespository.GetMemberForUpdate(User.GetMemberId());
            if (member == null) return BadRequest("cannot update member");
            var result = await photoService.UploadPhotoAsync(file);
            if (result.Error != null) return BadRequest(result.Error.Message);
            var photo = new Photo
            {
                Url = result.SecureUrl.AbsoluteUri,
                PublicId = result.PublicId,
                MemberId = User.GetMemberId()
            };
            if (member.ImageUrl == null)
            {
                member.ImageUrl = photo.Url;
                member.User.ImageUrl = photo.Url;
            }
            member.Photos.Add(photo);
            if (await uow.Complete()) return photo;
            return BadRequest("Problem Adding Photo");
        }
        [HttpPut("set-main-photo/{photoId}")]
        public async Task<ActionResult> SetMainPhoto(int photoId)
        {
            var member = await uow.MemberRespository.GetMemberForUpdate(User.GetMemberId());
            if (member == null) return BadRequest("cannot get member from token");
            var photo = member.Photos.SingleOrDefault(x => x.Id == photoId);
            if (member.ImageUrl == photo?.Url || photo == null)
            {
                return BadRequest("cannot set this as main Image");
            }
            member.ImageUrl = photo.Url;
            member.User.ImageUrl = photo.Url;
            if (await uow.Complete()) return NoContent();
            return BadRequest("Problem setting main Photo");
        }
        [HttpDelete("delete-photo/{photoId}")]
        public async Task<ActionResult> DeletePhoto(int photoId)
        {
            var member = await uow.MemberRespository.GetMemberForUpdate(User.GetMemberId());
            if (member == null) return BadRequest("cannot get member from token");
            var photo = member.Photos.SingleOrDefault(x => x.Id == photoId);
            if (photo == null || photo.Url == member.ImageUrl)
            {
                return BadRequest("This Photo cannot be Deleted");
            }
            if (photo.PublicId != null)
            {
                var result = await photoService.DeletePhotoAsync(photo.PublicId);
                if (result.Error != null) return BadRequest(result.Error.Message);
            }
            member.Photos.Remove(photo);
            if (await uow.Complete()) return Ok(); //save our changes to database 
            return BadRequest("Problem deleting the photo");
        }
    }
}