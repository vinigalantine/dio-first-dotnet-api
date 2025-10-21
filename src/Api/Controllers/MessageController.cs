using DioFirstDotnetApi.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DioFirstDotnetApi.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessageController(IMessageDomainService messageApplicationService) : ControllerBase
    {
        private readonly IMessageDomainService _messageApplicationService = messageApplicationService;

        [HttpGet]
        public IActionResult GetMessage()
        {
            var message = _messageApplicationService.GetHellowWorldMessage();
            return Ok(message);
        }
    }
}
