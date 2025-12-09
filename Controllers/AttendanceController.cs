using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NeweProekt.DTO;

namespace NeweProekt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        // Отметка посещения
        [HttpPost("mark")]
        public IActionResult MarkAttendance([FromBody] AttendanceMarkDto markInfo)
        {
            if (!TestData.Attendance.ContainsKey(markInfo.StudentId))
                TestData.Attendance[markInfo.StudentId] = new List<AttendanceStatusDto>();

            TestData.Attendance[markInfo.StudentId].Add(new AttendanceStatusDto
            {
                Date = markInfo.Date,
                Subject = markInfo.Subject,
                Status = markInfo.Status
            });

            return Ok(new { Status = "Marked", Info = markInfo });
        }

        // Статус посещаемости с расчетом процента
        [HttpGet("{studentId}/status")]
        public IActionResult GetAttendanceStatus(int studentId)
        {
            if (!TestData.Attendance.ContainsKey(studentId))
                return Ok(new List<AttendanceStatusDto>());

            var attendance = TestData.Attendance[studentId];
            int total = attendance.Count;
            int present = attendance.Count(a => a.Status == "Present");
            double percent = total == 0 ? 0 : present * 100.0 / total;

            return Ok(new
            {
                Attendance = attendance,
                Percent = percent
            });
        }

        // История посещаемости
        [HttpGet("{studentId}/history")]
        public IActionResult GetAttendanceHistory(int studentId)
        {
            return Ok(TestData.Attendance.ContainsKey(studentId) ? TestData.Attendance[studentId] : new List<AttendanceStatusDto>());
        }

        // Напоминания о необходимости отметки
        [HttpPost("reminder")]
        public IActionResult AttendanceReminder([FromBody] AttendanceReminderDto reminder)
        {
            return Ok(new { Status = "Reminder sent", Reminder = reminder });
        }

        // Уведомления при превышении порога пропусков
        [HttpGet("{studentId}/notifications")]
        public IActionResult GetAttendanceNotifications(int studentId)
        {
            if (!TestData.Attendance.ContainsKey(studentId))
                return Ok(new List<string>());

            var total = TestData.Attendance[studentId].Count;
            var absent = TestData.Attendance[studentId].Count(a => a.Status == "Absent");
            var notifications = new List<string>();
            if (total > 0 && absent * 100 / total > 25)
                notifications.Add("Превышен порог пропусков!");

            return Ok(notifications);
        }
    }
}
