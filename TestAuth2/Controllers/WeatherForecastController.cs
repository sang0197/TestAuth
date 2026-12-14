using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace TestAuth2.Controllers
{
    [ApiVersion("2")]
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries =
        [
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        ];

        [Tags("Authentication")]
        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }

        [HttpPost("{id:int}")]
        public IActionResult Get([FromRoute] int id,
            [FromQuery] string keyword,
            [FromHeader(Name = "X-Custom-Header")] string customHeader,
            [FromBody] WeatherForecast forecastDTO
            ) 
        {
            var forecast = new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(id)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            };
            return Ok(forecast);
        }

        //[HttpPost("uploadImage")]
        //[Consumes("multipart/form-data")]
        //public IActionResult Upload([FromForm] IFormFile file)
        //{
        //    return Ok(file.FileName);
        //}
    }
}
