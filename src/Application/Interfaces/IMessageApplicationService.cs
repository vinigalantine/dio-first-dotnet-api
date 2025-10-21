using DioFirstDotnetApi.Application.DTOs;

namespace DioFirstDotnetApi.Application.Interfaces;

public interface IMessageApplicationService
{
    MessageDto GetHelloWorldMessage();
}
