using DioFirstDotnetApi.Domain.Entities;
using DioFirstDotnetApi.Domain.Interfaces;

namespace DioFirstDotnetApi.Domain.Services;

public class MessageDomainService : IMessageDomainService
{
    public Message GetHellowWorldMessage()
    {
        return new Message(1, "Hello world!");
    }
}
