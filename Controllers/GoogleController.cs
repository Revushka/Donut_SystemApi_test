using DonutSystemsApi_test.Models;
using DonutSystemsApi_test.Services;
using DonutSystemsApi_test.Helper;
using Microsoft.AspNetCore.Http;
using Google.Apis.YouTubeAnalytics.v2;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using Microsoft.CodeAnalysis.Elfie.Serialization;

namespace DonutSystemsApi_test.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GoogleController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;
        private readonly JsonFileService _jsonFileService;
        public GoogleController(IWebHostEnvironment env, JsonFileService jsonFileService)
        {
            _env = env;
            _jsonFileService = jsonFileService;
        }

        //private readonly DonutContext _donutContext;

        //public GoogleController(DonutContext context)
        //{
        //    _donutContext = context;
        //}

        // -----------------------------
        // POST api/google/RedirectOnOAuthServer
        // -----------------------------
        [HttpPost("RedirectOnOAuthServer")]
        public IActionResult RedirectOnOAuthServer()
        {
            //[FromBody] CodeVerifierModel model
            //var codeVerifier = model.codeVerifier;
            var YouTubeScope = string.Join(" ", new[]
            {
                "https://www.googleapis.com/auth/youtube.readonly",
                "https://www.googleapis.com/auth/yt-analytics.readonly"
            });
            var redirecturl = "http://127.0.0.1:5500/html/callback.html";

            var codeVerifier = Guid.NewGuid().ToString();
            var codeChallenge = Sha256Helper.ComputeHash(codeVerifier);
            // Клієнт повинен зберегти його в localStorage і передати назад
            var url = GoogleOauthService.GenerateOauthRequestUrl(YouTubeScope, redirecturl, codeChallenge);

            return Ok(new
            {
                oauthUrl = url,
                codeVerifier = codeVerifier
                
            });
        }

        // -----------------------------
        // POST api/google/Code
        // -----------------------------
        [HttpPost("Code")]
        public async Task<IActionResult> Code([FromQuery] string code, [FromBody] string codeVerifier)
        {
            try
            {
                var redirecturl = "http://127.0.0.1:5500/html/callback.html";

                // 1. Обмін коду на токени
                var tokenResult = await GoogleOauthService.ExchangeCodeOnTokenAsync(code, codeVerifier, redirecturl);
                if (tokenResult == null || string.IsNullOrEmpty(tokenResult.AccessToken))
                {
                    return BadRequest("Token exchange failed");
                }

                // 2. Робота з Refresh Token
                if (!string.IsNullOrEmpty(tokenResult.RefreshToken))
                {
                    _jsonFileService.SafeRefreshToken(tokenResult.RefreshToken);
                }
                string currentRefreshToken = tokenResult.RefreshToken ?? _jsonFileService.GetRefreshToken();

                // 3. Ініціалізація сервісів Google
                var youtubeService = await GoogleOauthService.GetYouTubeService(tokenResult.AccessToken, currentRefreshToken);
                var analyticsService = await GoogleOauthService.GetYouTubeAnalyticsService(tokenResult.AccessToken, currentRefreshToken);

                // --- ЧАСТИНА А: Отримання профілю (YouTube Service) ---
                var channelRequest = youtubeService.Channels.List("snippet,statistics");
                channelRequest.Mine = true;
                var channelsResponse = await channelRequest.ExecuteAsync();
                var channel = channelsResponse.Items?.FirstOrDefault();
                if (channel == null) 
                {
                    return BadRequest("Channel not found");
                }
                // дописати логіку передачі даних
                var authUser = new AuthUser()
                {
                    Id = channel.Id,
                    userName = channel.Snippet.Title,
                    subCount = (int)(channel.Statistics.SubscriberCount ?? 0),
                    profileImage = channel.Snippet.Thumbnails.Default__.Url
                };

                var userData = _jsonFileService.AddOrUpdateUserData(authUser);
                

                // --- ЧАСТИНА Б: Отримання аналітики (Analytics Service) ---
                var reportRequest = analyticsService.Reports.Query();
                reportRequest.Ids = "channel==MINE";
                reportRequest.StartDate = DateTime.Now.AddDays(-30).ToString("yyyy-MM-dd");
                reportRequest.EndDate = DateTime.Now.ToString("yyyy-MM-dd");
                reportRequest.Metrics = "subscribersGained";
                reportRequest.Dimensions = "day";
                reportRequest.Sort = "day";

                var analyticsResponse = await reportRequest.ExecuteAsync();
                var chartData = new ChartDataResponse();

                if (analyticsResponse.Rows != null)
                {
                    foreach (var row in analyticsResponse.Rows)
                    {
                        string rawDate = row[0].ToString();
                        if (DateTime.TryParse(rawDate, out DateTime parseDate))
                        {
                            chartData.Dates.Add(parseDate.ToString("dd.MM"));
                        }
                        else
                        {
                            chartData.Dates.Add(rawDate);
                        }
                        chartData.Values.Add(Convert.ToInt32(row[1]));
                    }
                }

                // 4. Повертаємо об'єднаний об'єкт
                return Ok(new DashboardData
                {
                    User = userData.User,
                    Analytics = chartData
                });
            }
            catch (Exception ex)
            {
                // Логування помилки
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("Logout")]
        public async Task<IActionResult> Logout()
        {
            var refreshToken = _jsonFileService.GetRefreshToken("Google");

            if(string.IsNullOrEmpty(refreshToken))
            {
                return Ok(new {message = "No acctive token to revoke."});
            }

            try
            {
                await GoogleOauthService.RevokeTokenAsync(refreshToken);
                _jsonFileService.RemoveRefreshToken("Google");
                return Ok(new {message = "Token successfuly removed and session clear."});
            }
            catch(Exception)
            {
                _jsonFileService.RemoveRefreshToken("Google");
                return StatusCode(200, new{message = "Token revocation at Google, but local token cleared"});
            }
        }
    }
}
