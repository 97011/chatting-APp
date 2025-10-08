using System;
using API.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace API.Data;

public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    private IMemberRespository? _memberRespository;
    private IMessageRespository? _messageRespository;
    private ILikesRespository? _likesRespository;
    public IMemberRespository MemberRespository => _memberRespository ??= new MemberRespository(context);

    public IMessageRespository MessageRespository => _messageRespository ??= new MessageRespository(context);

    public ILikesRespository LikesRespository => _likesRespository ??= new LikesRespository(context);

    public async Task<bool> Complete()
    {
        try
        {
            return await context.SaveChangesAsync() > 0;
        }
        catch(DbUpdateException ex)
        {
            throw new Exception("An error occured while saving changes", ex);
        }
    }

    public bool HasChange()
    {
        return context.ChangeTracker.HasChanges();
    }
}