using Azure.Core;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.PeopleService.v1;
using Google.Apis.PeopleService.v1.Data;
using Google.Apis.Services;
using Microsoft.AspNetCore.WebUtilities;
using System.Collections.Generic;
using Google.Apis.Auth.OAuth2.Responses;
using DonutSystemsApi_test.Helper;
using Google.Apis.YouTube.v3;
using Microsoft.AspNetCore.Routing.Tree;
using Google.Apis.YouTubeAnalytics.v2;
using Microsoft.AspNetCore.Authentication;

namespace DonutSystemsApi_test.Services
{
    public partial class GoogleOauthService
    {
        private const string ClientID = "1060603001128-sivtauvvsuuoqstpa6ju5kahgdtvildv.apps.googleusercontent.com";
        private const string ClientSecret = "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";

        private const string TokenServerEndpoint = "https://oauth2.googleapis.com/token";
        private const string oAuthServerEndpoint = "https://accounts.google.com/o/oauth2/v2/auth";

        public static async Task<YouTubeService> GetYouTubeService(string accessToken, string refreshToken)
        {
            var credential = new UserCredential(new GoogleAuthorizationCodeFlow(
                new GoogleAuthorizationCodeFlow.Initializer
                {
                    ClientSecrets = new ClientSecrets()
                    {
                        ClientId = ClientID,
                        ClientSecret = ClientSecret
                    },
                    Scopes = new string[] { "https://www.googleapis.com/auth/youtube.readonly", "https://www.googleapis.com/auth/yt-analytics.readonly" }
                }),
                "user",
                new TokenResponse { AccessToken = accessToken, RefreshToken = refreshToken });
            return new YouTubeService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = "TestGoogleOauth2App"
            });
        }

        public static async Task<YouTubeAnalyticsService> GetYouTubeAnalyticsService(string accessToken, string refreshToken)
        {
            // Використовуємо ту саму логіку створення credential, що і вище
            var credential = new UserCredential(new GoogleAuthorizationCodeFlow(
                new GoogleAuthorizationCodeFlow.Initializer
                {
                    ClientSecrets = new ClientSecrets { ClientId = ClientID, ClientSecret = ClientSecret },
                    Scopes = new string[] { "https://www.googleapis.com/auth/yt-analytics.readonly" }
                }),
                "user",
                new TokenResponse { AccessToken = accessToken, RefreshToken = refreshToken });

            return new YouTubeAnalyticsService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = "TestGoogleOauth2App"
            });
}

        public static string GenerateOauthRequestUrl(string scope, string redirectUrl, string codeChallenge)
        {
            var queryParams = new Dictionary<string, string>
            {
                { "client_id", ClientID },
                { "redirect_uri", redirectUrl },
                { "response_type", "code" },
                { "scope", scope},
                { "code_challenge", codeChallenge },
                { "code_challenge_method", "S256" },
                { "access_type", "offline" }
            };
            var url = QueryHelpers.AddQueryString(oAuthServerEndpoint, queryParams);
            return url;
        }
        public static async Task<TokenResult> ExchangeCodeOnTokenAsync(string code, string codeVerifier, string redirecturl)
        {
            var authParams = new Dictionary<string, string>
            {
                { "client_id", ClientID },
                { "client_secret", ClientSecret },
                { "code", code },
                { "code_verifier", codeVerifier},
                { "grant_type", "authorization_code" }, //authorization_code
                { "redirect_uri", redirecturl}
            };

            var tokenResult = await HttpClientHelper.SendPostRequest<TokenResult>(TokenServerEndpoint, authParams);
            return tokenResult;

        }
        public static async Task<TokenResult> RefreshTokenAsync(string refreshToken)
        {
            var refreshParams = new Dictionary<string, string>
            {
                { "client_id", ClientID },
                { "client_secret", ClientSecret },
                { "grant_type", "refresh_token" },
                { "refresh_token", refreshToken },
                { "prompt", "consert"},
            };
            var tokenResult = await HttpClientHelper.SendPostRequest<TokenResult>(TokenServerEndpoint, refreshParams);
            return tokenResult;
        }

        public static async Task RevokeTokenAsync(string refreshToken)
        {
            var url = $"https://oauth2.googleapis.com/revoke?token={refreshToken}";

            using (var clinet = new HttpClient())
            {
                var response = await clinet.PostAsync(url, null);
            }
        }
    }
}