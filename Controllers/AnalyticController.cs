using DonutSystemsApi_test.Models;
using DonutSystemsApi_test.Services;
using DonutSystemsApi_test.Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Google.Apis.Services;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.YouTubeAnalytics.v2;
using System.Linq.Expressions;

namespace DonutSystemsApi_test.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class AnalyticController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;
        private readonly JsonFileService _jsonFileService;

        public AnalyticController (IWebHostEnvironment env, JsonFileService jsonFileService)
        {
            _env = env;
            _jsonFileService = jsonFileService;
        }

    [HttpGet("subscribers")]
    public async Task<IActionResult> GetSubscribersData()
    {
        try
        {
            // 1. Дістаємо збережений рефреш-токен з нашого JSON-файлу (або бази)
            string refreshToken = _jsonFileService.GetRefreshToken();
        
            if (string.IsNullOrEmpty(refreshToken))
            {
                return Unauthorized("No refresh token found. Please login again.");
            }

            // 2. Отримуємо новий Access Token через GoogleOauthService
            // (Примітка: ExchangeCodeOnTokenAsync зазвичай дає обидва, 
            // але для аналітики нам потрібен актуальний access_token)
            var tokenResponse = await GoogleOauthService.RefreshTokenAsync(refreshToken);
            string accessToken = tokenResponse.AccessToken;

            // 3. Створюємо сервіс аналітики
            var analyticsService = await GoogleOauthService.GetYouTubeAnalyticsService(accessToken, refreshToken);

            // 4. Налаштовуємо запит (та сама логіка, що й у методі Code)
            var reportRequest = analyticsService.Reports.Query();
            reportRequest.Ids = "channel==MINE";
            reportRequest.StartDate = DateTime.Now.AddDays(-30).ToString("yyyy-MM-dd");
            reportRequest.EndDate = DateTime.Now.ToString("yyyy-MM-dd");
            reportRequest.Metrics = "subscribersGained";
            reportRequest.Dimensions = "day";
            reportRequest.Sort = "day";

            var response = await reportRequest.ExecuteAsync();
            var chartData = new ChartDataResponse();

            if (response.Rows != null)
            {
                foreach (var row in response.Rows)
                {
                    string rawDate = row[0].ToString();
                    if (DateTime.TryParse(rawDate, out DateTime parseDate))
                        chartData.Dates.Add(parseDate.ToString("dd.MM"));
                    else
                        chartData.Dates.Add(rawDate);

                chartData.Values.Add(Convert.ToInt32(row[1]));
            }
        }

        return Ok(chartData);
    }
    catch (Exception ex)
    {
        return StatusCode(500, $"Помилка завантаження підписників: {ex.Message}");
    }
}

        [HttpGet("donation-data")]
        public IActionResult GetDonationData()
        {
            var donationData = new ChartDataResponse
            {
                Dates = new List<string> {"13.12", "14.12", "16.12", "17.12", "18.12", "20.12", "22.12"},
                Values = new List<int> {10, 20, 30, 45, 60, 80, 100}
            };

            return Ok(donationData);
        }
    }

}