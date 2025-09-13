using Microsoft.AspNetCore.Mvc;
using SendEmailUsingMailKit.Services.Tempest.Services;

namespace SendEmailUsingMailKit.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EmailController : ControllerBase
    {
        private readonly IMailer _mailer;

        public EmailController(IMailer mailer)
        {
            _mailer = mailer;
        }


        [HttpGet]
        [Route("export")]
        public async Task<IActionResult> ExportWeatherReport()
        {
            await _mailer.SendEmailAsync("temp-email@gmail.com", "Weather Report", "Detailed Weather Report");
            return NoContent();
        }
    }
}
