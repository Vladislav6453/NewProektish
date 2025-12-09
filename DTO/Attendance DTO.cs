namespace NeweProekt.DTO
{
    public class AttendanceMarkDto
    {
        public int StudentId { get; set; }
        public string Subject { get; set; }
        public string Date { get; set; }
        public string Status { get; set; } // Present / Absent
    }

    public class AttendanceStatusDto
    {
        public string Date { get; set; }
        public string Subject { get; set; }
        public string Status { get; set; }
    }

    public class AttendanceReminderDto
    {
        public int StudentId { get; set; }
        public string Message { get; set; }
    }

}
