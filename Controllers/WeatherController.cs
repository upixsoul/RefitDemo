using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace RefitDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WeatherController : ControllerBase
    {
        // GET: api/<WeatherController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return ["value1", "value2"];
        }

        // GET api/<WeatherController>/5
        [HttpGet("{city}")]
        public string Get(string city)
        {
            var result = new
            {
                City = city,
                Temperature = "28°C",
                Condition = "Sunny"
            };
            string jsonString = JsonSerializer.Serialize(result);
            return jsonString;
        }

    }
}
