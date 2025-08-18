namespace REMS.API.DTOs
{
    public class LogCreateDto
    {
        public int UserId { get; set; }
        public string OperationType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string UserIP { get; set; } = string.Empty;
    }

    public class LogFilterDto
    {
        public int? UserId { get; set; }
        public string? Status { get; set; }
        public string? OperationType { get; set; }
        public string? Description { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? UserIP { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class LogResponseDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string OperationType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string UserIP { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
    }
}
