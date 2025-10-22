using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace WEBAPI_Configuration_Demo_1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConfigDemoController : ControllerBase
    {
        private readonly IConfiguration _config;
        public ConfigDemoController(IConfiguration config)
        {
            _config = config;
        }
        [HttpGet]
        public IActionResult GetAppSettings()
        {
            var App_Name = _config["AppSettings:ApplicationName"];
            var version=_config["AppSettings:version"];
            return Ok(new {App_Name, version});
        }

    }
}
