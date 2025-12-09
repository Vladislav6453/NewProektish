namespace NeweProekt.DTO
{
    // Тестовые хранилища
    public static class TestData
    {
        // Список предметов и прогресс
        public static List<SubjectDto> Subjects = new()
    {
        new SubjectDto { Id = 1, Name = "Математика", Teacher = "Иванов И.И.", Progress = 0 },
        new SubjectDto { Id = 2, Name = "Физика", Teacher = "Петров П.П.", Progress = 0 }
    };

        // Учебные материалы и дедлайны
        public static Dictionary<int, List<MaterialDto>> Materials = new()
    {
        { 1, new List<MaterialDto>
            {
                new MaterialDto { Title = "Лекция 1", Type = "pdf", Deadline = "2025-12-15" },
                new MaterialDto { Title = "Практика 1", Type = "docx", Deadline = "2025-12-20" }
            }
        },
        { 2, new List<MaterialDto>
            {
                new MaterialDto { Title = "Лекция 1", Type = "pdf", Deadline = "2025-12-10" },
                new MaterialDto { Title = "Практика 1", Type = "docx", Deadline = "2025-12-18" }
            }
        }
    };

        // История отправленных заданий
        public static Dictionary<int, List<SubmissionHistoryDto>> Submissions = new()
    {
        { 1, new List<SubmissionHistoryDto>
            {
                new SubmissionHistoryDto { Assignment = "Практика 1", Status = "Checked", Score = 85 }
            }
        },
        { 2, new List<SubmissionHistoryDto>
            {
                new SubmissionHistoryDto { Assignment = "Практика 1", Status = "Checked", Score = 55 }
            }
        }
    };

        // Посещаемость
        public static Dictionary<int, List<AttendanceStatusDto>> Attendance = new()
    {
        { 1, new List<AttendanceStatusDto>
            {
                new AttendanceStatusDto { Date = "2025-12-01", Subject = "Математика", Status = "Present" },
                new AttendanceStatusDto { Date = "2025-12-01", Subject = "Физика", Status = "Absent" }
            }
        }
    };

        // Расписание 
        public static List<ScheduleItemDto> Schedule = new()
    {
        new ScheduleItemDto { Subject = "Математика", Teacher = "Иванов И.И.", Time = "09:00", Room = "101", Type = "Лекция" },
        new ScheduleItemDto { Subject = "Физика", Teacher = "Петров П.П.", Time = "11:00", Room = "202", Type = "Практика" },
        new ScheduleItemDto { Subject = "Химия", Teacher = "Сидоров С.С.", Time = "13:00", Room = "303", Type = "Лабораторная" }
    };
    }

}
