using Back.Interfaces;
using Back.Services;
using Microsoft.AspNetCore.Mvc;

namespace Back.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {

        private readonly ILogger<WeatherForecastController> _logger;

        private IMainClassBL _myMainclass;
        public WeatherForecastController(ILogger<WeatherForecastController> logger, IMainClassBL myMainclass)
        {
            _logger = logger;
            _myMainclass = myMainclass;
        }


        
        [HttpGet]
        [Route("GetReshoma")]
        public IEnumerable<WeatherForecast> Get([FromRoute]int num)
        {

            return _myMainclass.callReshima(5);
        }
    }
}
