using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NeweProekt.DTO;

namespace NeweProekt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnalyticsController : ControllerBase
    {
        // Подробная аналитика
        [HttpGet("{studentId}")]
        public IActionResult GetAnalytics(int studentId)
        {
            var analytics = new AnalyticsDto
            {
                AttendanceGraph = "URL_to_chart",
                PerformanceBySubject = new List<SubjectPerformanceDto>(),
                RiskZones = new List<string>(),
                Recommendations = "",
                SemesterReport = "",
                MotivationQuotes = new List<string>(),
                ComparisonWithGroup = new ComparisonDto { AverageScore = 80 }
            };

            foreach (var subject in TestData.Subjects)
            {
                int score = TestData.Submissions.ContainsKey(subject.Id)
                    ? (int)TestData.Submissions[subject.Id].Average(s => s.Score)
                    : 0;

                analytics.PerformanceBySubject.Add(new SubjectPerformanceDto
                {
                    Subject = subject.Name,
                    Score = score
                });

                if (score < 60)
                    analytics.RiskZones.Add(subject.Name);
            }

            analytics.Recommendations = analytics.RiskZones.Any()
                ? "Сфокусируйтесь на предметах с низкой успеваемостью"
                : "Отличная успеваемость";

            analytics.SemesterReport = $"Пройдено {TestData.Subjects.Count} предметов";
            analytics.MotivationQuotes = new List<string> { "Продолжайте в том же духе!" };

            return Ok(analytics);
        }
    }
}
