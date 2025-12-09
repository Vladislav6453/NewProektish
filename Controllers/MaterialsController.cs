using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NeweProekt.DTO;

namespace NeweProekt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MaterialsController : ControllerBase
    {
        // Список дисциплин по семестрам и расчет прогресса
        [HttpGet]
        public IActionResult GetSubjects()
        {
            foreach (var subject in TestData.Subjects)
            {
                if (TestData.Submissions.ContainsKey(subject.Id))
                {
                    var submissions = TestData.Submissions[subject.Id];
                    var total = TestData.Materials[subject.Id].Count;
                    subject.Progress = total == 0 ? 0 : (submissions.Count * 100 / total);
                }
            }
            return Ok(TestData.Subjects);
        }

        // Доступ к материалам дисциплины
        [HttpGet("{subjectId}/materials")]
        public IActionResult GetMaterials(int subjectId)
        {
            return Ok(TestData.Materials.ContainsKey(subjectId) ? TestData.Materials[subjectId] : new List<MaterialDto>());
        }

        // Загрузка выполненного задания
        [HttpPost("{subjectId}/submit")]
        public IActionResult SubmitAssignment(int subjectId, [FromBody] SubmissionDto submission)
        {
            if (!TestData.Submissions.ContainsKey(subjectId))
                TestData.Submissions[subjectId] = new List<SubmissionHistoryDto>();

            TestData.Submissions[subjectId].Add(new SubmissionHistoryDto
            {
                Assignment = submission.FileName ?? submission.Link ?? submission.Text,
                Status = "Pending",
                Score = 0
            });

            return Ok(new { Status = "Submitted", Submission = submission });
        }

        // История отправленных заданий
        [HttpGet("{subjectId}/history")]
        public IActionResult GetSubmissionHistory(int subjectId)
        {
            return Ok(TestData.Submissions.ContainsKey(subjectId) ? TestData.Submissions[subjectId] : new List<SubmissionHistoryDto>());
        }

        // Статистика по предмету
        [HttpGet("{subjectId}/stats")]
        public IActionResult GetSubjectStats(int subjectId)
        {
            if (!TestData.Submissions.ContainsKey(subjectId))
                return Ok(new SubjectStatsDto { Average = 0, CurrentScore = 0, GroupRanking = 0 });

            var submissions = TestData.Submissions[subjectId];
            int average = submissions.Any() ? (int)submissions.Average(s => s.Score) : 0;

            return Ok(new SubjectStatsDto
            {
                Average = average,
                CurrentScore = submissions.LastOrDefault()?.Score ?? 0,
                GroupRanking = 1 // заглушка
            });
        }

        // Общение с преподавателем
        [HttpPost("{subjectId}/message")]
        public IActionResult MessageTeacher(int subjectId, [FromBody] MessageTeacherDto message)
        {
            return Ok(new { Status = "Message sent", Message = message });
        }
    }
}
