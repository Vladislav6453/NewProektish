namespace NeweProekt.DTO
{
    public class SubjectPerformanceDto
    {
        public string Subject { get; set; }
        public int Score { get; set; }
    }

    public class ComparisonDto
    {
        public int AverageScore { get; set; }
    }

    public class AnalyticsDto
    {
        public string AttendanceGraph { get; set; }
        public List<SubjectPerformanceDto> PerformanceBySubject { get; set; }
        public List<string> RiskZones { get; set; }
        public string Recommendations { get; set; }
        public string SemesterReport { get; set; }
        public List<string> MotivationQuotes { get; set; }
        public ComparisonDto ComparisonWithGroup { get; set; }
    }

}
