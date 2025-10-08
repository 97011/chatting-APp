using API.Entities;
namespace API.Interfaces;

public interface IUnitOfWork
{
    IMemberRespository MemberRespository { get; }
    IMessageRespository MessageRespository { get; }
    ILikesRespository LikesRespository { get; }
    Task<bool> Complete();
    bool HasChange();
}