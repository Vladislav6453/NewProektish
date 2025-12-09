using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NeweProekt.DTO;

namespace NeweProekt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        // Получение всех элементов дашборда
        [HttpGet]
        public IActionResult GetDashboard(int studentId)
        {
            var dashboard = new DashboardDto
            {
                Schedule = "Ссылка на расписание API",
                Materials = "Ссылка на материалы и задания API",
                Attendance = "Ссылка на посещаемость API",
                Analytics = "Ссылка на аналитику API",
                Notifications = new List<string>()
            };

            // Добавляем уведомления о дедлайнах
            foreach (var kvp in TestData.Materials)
            {
                foreach (var mat in kvp.Value)
                {
                    var deadline = DateTime.Parse(mat.Deadline);
                    if ((deadline - DateTime.Today).TotalDays <= 3)
                        dashboard.Notifications.Add($"Скоро дедлайн: {mat.Title}");
                }
            }

            // Добавляем уведомления о посещаемости
            if (TestData.Attendance.ContainsKey(studentId))
            {
                int total = TestData.Attendance[studentId].Count;
                int absent = TestData.Attendance[studentId].Count(a => a.Status == "Absent");
                if (total > 0 && absent * 100 / total > 25) // пример порога
                    dashboard.Notifications.Add("Превышен порог пропусков!");
            }

            return Ok(dashboard);
        }
    }
}
