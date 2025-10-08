using System;
using API.DTOs;
using API.Entities;
using API.Extensions;
using API.Helpers;
using API.Interfaces;
using Microsoft.AspNetCore.Mvc;
namespace API.Controllers;

public class MessagesController(IUnitOfWork uow) : BaseApiController
{
    [HttpPost]
    public async Task<ActionResult<MessageDto>> CreateMessage(CreateMessageDto createMessageDto)
    {
        var sender = await uow.MemberRespository.GetMemberByIdAsync(User.GetMemberId());
        var recipient = await uow.MemberRespository.GetMemberByIdAsync(createMessageDto.RecipientId);
        if (recipient == null || sender == null || sender.Id == createMessageDto.RecipientId)
            return BadRequest("Cannot send this message");
        var message = new Message
        {
            SenderId = sender.Id,
            RecipientId = recipient.Id,
            Content = createMessageDto.Content
        };
        uow.MessageRespository.AddMessage(message);
        if (await uow.Complete()) return message.ToDtos();
        return BadRequest("Failed to send message");
    }
    [HttpGet]
    public async Task<ActionResult<PaginatedResult<MessageDto>>> GetMessagesByContainer([FromQuery] MessageParams messageParams)
    {
        messageParams.MemberId = User.GetMemberId();
        return await uow.MessageRespository.GetMessagesForMember(messageParams);
    }
    [HttpGet("thread/{recipientId}")]
    public async Task<ActionResult<IReadOnlyList<MessageDto>>> GetMessageThread(string recipientId)
    {
        return Ok(await uow.MessageRespository.GetMessageThread(User.GetMemberId(), recipientId));
    }
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteMessage(string id)
    {
        var memberId = User.GetMemberId();
        var message = await uow.MessageRespository.GetMessage(id);
        if (message == null) return BadRequest("cannot Delete the Message");
        if (message.SenderId != memberId && message.RecipientId != memberId) return BadRequest("You Cannot Delete message");
        if (message.SenderId == memberId) message.SenderDelated = true;
        if (message.RecipientId == memberId) message.RecipientDeleted = true;
        if (message is { SenderDelated: true, RecipientDeleted: true })
        {
            uow.MessageRespository.DelteMessage(message);
        }
        if (await uow.Complete()) return Ok();
        return BadRequest("Problem deleting Message");
    }
}