using System.ComponentModel.DataAnnotations;

namespace AitdDailyReport.Share
{
    public class Request
    {
        public int Id { get; set; }
        [Required]
        public int? EmployeeCode { get; set; }
        [Required]
        public string RequestText { get; set; } = string.Empty;
    }
}