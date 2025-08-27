using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AitdDailyReport.Share
{
    public class DailyReport
    {
        public int Id { get; set; }
        [Required]
        public DateTime Date { get; set; }
        [Required]
        public int? EmployeeCode { get; set; }
        public List<WorkItem> WorkItems { get; set; } = new();
    }

    public class WorkItem
    {
        public int Id { get; set; }
        public int DailyReportId { get; set; }
        [MaxLength(50)]
        public string? ProductCode { get; set; }
        [Required, MaxLength(50)]
        public string WorkCode { get; set; } = string.Empty;
        [Required]
        public int? WorkMins { get; set; }
        [MaxLength(100)]
        public string? Assembly1 { get; set; }
        [MaxLength(100)]
        public string? Assembly2 { get; set; }
        [MaxLength(100)]
        public string? Assembly3 { get; set; }
        [MaxLength(100)]
        public string? Assembly4 { get; set; }
    }

    // 製番マスタ用
    public class ProductCodeOption
    {
        public int Id { get; set; }
        [Required, MaxLength(50)]
        public string ProductCode { get; set; } = string.Empty;
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        public string Display => $"{ProductCode} {Name}";
    }

    // 作業コードマスタ用
    public class WorkCodeOption
    {
        public int Id { get; set; }
        [Required, MaxLength(50)]
        public string WorkCode { get; set; } = string.Empty;
        [Required, MaxLength(50)]
        public string Name { get; set; } = string.Empty;
        public string Display => $"{WorkCode} {Name}";
    }

    // 社員コードマスタ用
    public class EmployeeCodeOption
    {
        public int Id { get; set; }
        [Required]
        public int EmployeeCode { get; set; }
        [Required, MaxLength(50)]
        public string Name { get; set; } = string.Empty;
        public string Display => $"{EmployeeCode} {Name}";
    }
}
