namespace NeweProekt.DTO
{
    public class SubjectDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Teacher { get; set; }
        public int Progress { get; set; } // %
    }

    public class MaterialDto
    {
        public string Title { get; set; }
        public string Type { get; set; } // pdf, docx и т.д.
        public string Deadline { get; set; }
    }

    public class SubmissionDto
    {
        public string FileName { get; set; }
        public string FileUrl { get; set; }
        public string Text { get; set; }
        public string Link { get; set; }
    }

    public class SubmissionHistoryDto
    {
        public string Assignment { get; set; }
        public string Status { get; set; } // Checked, Pending
        public int Score { get; set; }
    }

    public class SubjectStatsDto
    {
        public int Average { get; set; }
        public int CurrentScore { get; set; }
        public int GroupRanking { get; set; }
    }

    public class MessageTeacherDto
    {
        public string Message { get; set; }
    }

}
