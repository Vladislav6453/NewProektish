namespace NeweProekt.DTO
{
    public class ScheduleItemDto
    {
        public string Subject { get; set; }
        public string Teacher { get; set; }
        public string Time { get; set; }
        public string Room { get; set; }
        public string Type { get; set; } // Лекция / Практика
    }

    public class ScheduleReminderDto
    {
        public string Subject { get; set; }
        public string Time { get; set; }
    }

    public class ScheduleColorDto
    {
        public string Subject { get; set; }
        public string Color { get; set; }
    }

}
