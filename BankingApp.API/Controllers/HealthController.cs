using Microsoft.AspNetCore.Mvc;

namespace BankingApp.API.Controllers
{
    [ApiController]
    [Route("health")]
    public class HealthController : ControllerBase
    {
        [HttpGet("live")]
        public IActionResult Live() => Ok(new { status = "ok" });

        [HttpGet("ready")]
        public IActionResult Ready() => Ok(new { status = "ready" });
    }
}
