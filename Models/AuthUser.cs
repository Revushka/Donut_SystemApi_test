namespace DonutSystemsApi_test.Models
{
    public class AuthUser
    {
        public string Id {get; set;} = null!;
        public string userName { get; set; } = null!;
        public int subCount { get; set; }
        public string profileImage { get; set; } = null!;

    }

    public class AuthToken
    {
        public string Provider { get; set; } = "Google";
        public string RefreshToken { get; set; } = null!;
    }

    public class CodeVerifierModel
    {
        public string codeVerifier { get; set; } = null!;
    }
}