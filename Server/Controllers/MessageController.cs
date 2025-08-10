using Microsoft.AspNetCore.Mvc;
using Server.Extention;
using Server.Model;
using Server.Service;

namespace Server.Controllers
{
    [ApiController]
    [Route("api/v1")]
    public class MessageController(
        ILogger<MessageController> logger,
        ServerConfig config
        ) : Controller
    {
        [HttpPost]
        [Route("ParseMessage")]
        public async Task<IActionResult> ParseMessage()
        {            
            var rawRequestBody = await Request.GetRawBodyAsync();

            if (JsonHandler.JsonValid(rawRequestBody, config.Filters))
                logger.LogInformation(rawRequestBody);

            return Ok();
        }
    }
}
