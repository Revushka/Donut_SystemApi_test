namespace DonutSystemsApi_test.Models
{
    public class UserData
    {
        public AuthUser User { get; set; } = null!;
        public AuthToken Token { get; set; } = null!;
    }
    public class DashboardData
    {
        public AuthUser User {get; set;} = null!;
        public ChartDataResponse Analytics {get; set;} = null!;
    }
    public class ChartDataResponse
    {
        public List<string> Dates { get; set; } = new List<string>();
        public List<int> Values { get; set; } = new List<int>();
    }
}