using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DailyReport.Server.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AitdDailyReport.Share;

namespace DailyReport.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkCodeOptionsController : ControllerBase
    {
        private readonly DailyReportDbContext _context;

        public WorkCodeOptionsController(DailyReportDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<WorkCodeOption>>> GetWorkCodeOptions()
        {
            try
            {
                var options = await _context.WorkCodeOptions
                    .Select(x => new WorkCodeOption
                    {
                        Id = x.Id,
                        WorkCode = x.WorkCode,
                        Name = x.Name
                    })
                    .ToListAsync();
                return options;
            }
            catch
            {
                // データベース接続エラー時はダミーデータを返す
                var dummyOptions = new List<WorkCodeOption>
                {
                    new WorkCodeOption { Id = 1, WorkCode = "001", Name = "開発作業" },
                    new WorkCodeOption { Id = 2, WorkCode = "002", Name = "テスト作業" },
                    new WorkCodeOption { Id = 3, WorkCode = "003", Name = "会議" }
                };
                return await Task.FromResult(dummyOptions);
            }
        }
    }
}
