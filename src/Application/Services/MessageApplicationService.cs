using DioFirstDotnetApi.Application.DTOs;
using DioFirstDotnetApi.Application.Interfaces;
using DioFirstDotnetApi.Domain.Interfaces;

namespace DioFirstDotnetApi.Application.Services;

public class MessageApplicationService(IMessageDomainService messageService) : IMessageApplicationService
{
    private readonly IMessageDomainService _messageService = messageService;

    public MessageDto GetHelloWorldMessage()
    {
        var message = _messageService.GetHellowWorldMessage();

        return new MessageDto
        {
            Id = message.Id,
            Content = message.Content,
            CreatedAt = message.CreatedAt,
        };
    }
}
