using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DailyReport.Server.Data;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System.Text;
using System.IO;
using System.Text.Encodings.Web;

namespace DailyReport.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DailyReportsController : ControllerBase
    {
        private readonly DailyReportDbContext _context;

        public DailyReportsController(DailyReportDbContext context)
        {
            _context = context;
            // Shift-JISエンコーディングを有効化
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AitdDailyReport.Share.DailyReport>>> GetDailyReports()
        {
            try
            {
                return await _context.DailyReports
                    .Include(d => d.WorkItems)
                    .OrderByDescending(r => r.Date)
                    .ToListAsync();
            }
            catch
            {
                // データベース接続エラー時はダミーデータを返す
                var dummyReports = new List<AitdDailyReport.Share.DailyReport>
                {
                    new AitdDailyReport.Share.DailyReport
                    {
                        Id = 1,
                        Date = DateTime.Today,
                        EmployeeCode = 1,
                        WorkItems = new List<AitdDailyReport.Share.WorkItem>()
                    }
                };
                return await Task.FromResult(dummyReports);
            }
        }

        [HttpPost]
        public async Task<ActionResult<AitdDailyReport.Share.DailyReport>> PostDailyReport(AitdDailyReport.Share.DailyReport report)
        {
            var jst = TimeZoneInfo.FindSystemTimeZoneById("Tokyo Standard Time");
            var jstDate = new DateTime(report.Date.Year, report.Date.Month, report.Date.Day, 0, 0, 0, DateTimeKind.Unspecified);
            var jstOffset = new DateTimeOffset(jstDate, jst.GetUtcOffset(jstDate));
            report.Date = jstOffset.UtcDateTime;
            _context.DailyReports.Add(report);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetDailyReports), new { id = report.Id }, report);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutDailyReport(int id, AitdDailyReport.Share.DailyReport report)
        {
            if (id != report.Id)
            {
                return BadRequest();
            }
            var jst = TimeZoneInfo.FindSystemTimeZoneById("Tokyo Standard Time");
            var jstDate = new DateTime(report.Date.Year, report.Date.Month, report.Date.Day, 0, 0, 0, DateTimeKind.Unspecified);
            var jstOffset = new DateTimeOffset(jstDate, jst.GetUtcOffset(jstDate));
            report.Date = jstOffset.UtcDateTime;

            // 既存の日報と作業項目を取得
            var existingReport = await _context.DailyReports.Include(d => d.WorkItems).FirstOrDefaultAsync(d => d.Id == id);
            if (existingReport == null)
            {
                return NotFound();
            }

            // 基本情報を更新
            existingReport.Date = report.Date;
            existingReport.EmployeeCode = report.EmployeeCode;

            // 作業項目の同期
            // 既存IDリスト
            var existingIds = existingReport.WorkItems.Select(w => w.Id).ToList();
            var newIds = report.WorkItems.Select(w => w.Id).ToList();

            // 削除された作業項目
            var toRemove = existingReport.WorkItems.Where(w => !newIds.Contains(w.Id)).ToList();
            foreach (var item in toRemove)
            {
                _context.WorkItems.Remove(item);
            }

            // 追加・更新
            foreach (var item in report.WorkItems)
            {
                var existingItem = existingReport.WorkItems.FirstOrDefault(w => w.Id == item.Id);
                if (existingItem != null)
                {
                    // 更新
                    existingItem.ProductCode = item.ProductCode;
                    existingItem.WorkCode = item.WorkCode;
                    existingItem.WorkMins = item.WorkMins;
                    existingItem.Assembly1 = item.Assembly1;
                    existingItem.Assembly2 = item.Assembly2;
                    existingItem.Assembly3 = item.Assembly3;
                    existingItem.Assembly4 = item.Assembly4;
                }
                else
                {
                    // 追加
                    var newItem = new AitdDailyReport.Share.WorkItem
                    {
                        ProductCode = item.ProductCode,
                        WorkCode = item.WorkCode,
                        WorkMins = item.WorkMins,
                        Assembly1 = item.Assembly1,
                        Assembly2 = item.Assembly2,
                        Assembly3 = item.Assembly3,
                        Assembly4 = item.Assembly4,
                        DailyReportId = existingReport.Id
                    };
                    existingReport.WorkItems.Add(newItem);
                }
            }

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDailyReport(int id)
        {
            var report = await _context.DailyReports.Include(d => d.WorkItems).FirstOrDefaultAsync(d => d.Id == id);
            if (report == null)
            {
                return NotFound();
            }
            _context.WorkItems.RemoveRange(report.WorkItems);
            _context.DailyReports.Remove(report);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AitdDailyReport.Share.DailyReport>> GetDailyReport(int id)
        {
            var report = await _context.DailyReports
                .Include(d => d.WorkItems)
                .FirstOrDefaultAsync(d => d.Id == id);
            if (report == null)
            {
                return NotFound();
            }
            return report;
        }

        [HttpGet("csv")]
        public async Task<IActionResult> GetCsv([FromQuery] DateTime start, [FromQuery] DateTime end)
        {
            var jst = TimeZoneInfo.FindSystemTimeZoneById("Tokyo Standard Time");
            var startJst = new DateTime(start.Year, start.Month, start.Day, 0, 0, 0, DateTimeKind.Unspecified);
            var endJst = new DateTime(end.Year, end.Month, end.Day, 0, 0, 0, DateTimeKind.Unspecified);
            var startUtc = TimeZoneInfo.ConvertTimeToUtc(startJst, jst);
            var endUtc = TimeZoneInfo.ConvertTimeToUtc(endJst, jst);

            var reports = await _context.DailyReports
                .Include(d => d.WorkItems)
                .Where(r => r.Date >= startUtc && r.Date <= endUtc)
                .OrderBy(r => r.Date)
                .ToListAsync();

            var sb = new StringBuilder();
            foreach (var report in reports)
            {
                foreach (var item in report.WorkItems)
                {
                    sb.AppendLine($"{report.Date.ToLocalTime():yyyy/MM/dd},{report.EmployeeCode},{item.ProductCode},{item.Assembly1},{item.Assembly2},{item.Assembly3},{item.Assembly4},{item.WorkCode},{item.WorkMins}");
                }
            }
            var sjis = Encoding.GetEncoding("shift_jis");
            var bytes = sjis.GetBytes(sb.ToString());
            return File(bytes, "text/csv", "dailyreports.csv");
        }

        [HttpGet("paged")]
        public async Task<ActionResult<PagedResult<AitdDailyReport.Share.DailyReport>>> GetDailyReportsPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] int employeeCode = 0)
        {
            var query = _context.DailyReports.AsQueryable();
            if (employeeCode != 0)
            {
                query = query.Where(r => r.EmployeeCode == employeeCode);
            }
            var filteredQuery = query.Include(d => d.WorkItems).OrderByDescending(r => r.Date).ThenByDescending(r => r.Id);
            var total = await filteredQuery.CountAsync();
            var items = await filteredQuery.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            return new PagedResult<AitdDailyReport.Share.DailyReport> { Items = items, TotalCount = total };
        }

        public class PagedResult<T>
        {
            public List<T> Items { get; set; } = new();
            public int TotalCount { get; set; }
        }
    }
}
