using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NeweProekt.DTO;

namespace NeweProekt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ScheduleController : ControllerBase
    {
        // Просмотр расписания на день
        [HttpGet("day")]
        public IActionResult GetScheduleForDay()
        {
            return Ok(TestData.Schedule); // Добавим TestData.Schedule аналогично Materials/Attendance
        }

        // Просмотр расписания на неделю
        [HttpGet("week")]
        public IActionResult GetScheduleForWeek()
        {
            return Ok(TestData.Schedule);
        }

        // Просмотр расписания на месяц
        [HttpGet("month")]
        public IActionResult GetScheduleForMonth()
        {
            return Ok(TestData.Schedule);
        }

        // Автоматическое напоминание о начале пары
        [HttpPost("reminder")]
        public IActionResult SetReminder([FromBody] ScheduleReminderDto reminder)
        {
            return Ok(new { Status = "Reminder set", Reminder = reminder });
        }

        // Цветовая маркировка индивидуальной пары
        [HttpPost("color")]
        public IActionResult SetColorForClass([FromBody] ScheduleColorDto colorInfo)
        {
            return Ok(new { Status = "Color set", Info = colorInfo });
        }

        // Уведомления об изменениях в расписании
        [HttpGet("notifications")]
        public IActionResult GetScheduleNotifications()
        {
            var notifications = new List<string>();

            foreach (var kvp in TestData.Materials)
            {
                foreach (var mat in kvp.Value)
                {
                    var deadline = DateTime.Parse(mat.Deadline);
                    if ((deadline - DateTime.Today).TotalDays <= 3)
                        notifications.Add($"Скоро дедлайн: {mat.Title}");
                }
            }

            return Ok(notifications);
        }

        // Привязка домашних заданий к занятиям
        [HttpGet("{subjectId}/assignments")]
        public IActionResult GetAssignmentsForClass(int subjectId)
        {
            return Ok(TestData.Materials.ContainsKey(subjectId) ? TestData.Materials[subjectId] : new List<MaterialDto>());
        }
    }
}
