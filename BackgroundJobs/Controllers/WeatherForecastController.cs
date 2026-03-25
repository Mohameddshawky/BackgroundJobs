using Hangfire;
using Microsoft.AspNetCore.Mvc;

namespace BackgroundJobs.Controllers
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
            //   BackgroundJob.Enqueue(() => sendMessage("shawky@email.com"));
            ////Fire-and-forget job: It is executed only once and almost immediately after it is created. It is used to perform a task in the background without delaying the response to the user.
            ////does not delay api response and it is executed immediately after the api response
            ////if it take time to execute it will not affect the api response time
            ////if it fail it will not affect the api response but it will be retried according to the retry policy
            /////////////////////////////////////////////////////////////////////////////////////
            ///

            Console.WriteLine(DateTime.Now);
            //BackgroundJob.Schedule(() => sendMessage("shawkyyyy"), TimeSpan.FromSeconds(60));
            ////Delayed job: It is executed only once but after a specified delay. It is used to schedule a task to be performed in the future.
             

            RecurringJob.AddOrUpdate("send-email-job", () => sendMessage("shawkyyyy"), Cron.Minutely);
            //Recurring job: It is executed repeatedly at specified intervals. It is used to perform a task on a regular basis, such as sending a daily email or cleaning up old data.
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }
        [ApiExplorerSettings(IgnoreApi = true)]//to hide this method from swagger and solve mapping problem
        public void sendMessage(string email)
        {
            Console.WriteLine($"Email Sent at{DateTime.Now}");
        }
    }
}
