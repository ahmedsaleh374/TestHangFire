using Hangfire;
using Microsoft.AspNetCore.Mvc;

namespace TestHangFire.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            //BackgroundJob.Enqueue(()=> SendMessage("ahmed saleh"));
            //Console.WriteLine(DateTime.Now);
            //BackgroundJob.Schedule(() => SendMessage("ahmed saleh"),TimeSpan.FromSeconds(30));
            //RecurringJob.AddOrUpdate(() => SendMessage("ahmed saleh"),Cron.Minutely);
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        public void SendMessage(string email) 
        {
            Console.WriteLine($"{email} is sending at {DateTime.Now}");
        }
    }
}
