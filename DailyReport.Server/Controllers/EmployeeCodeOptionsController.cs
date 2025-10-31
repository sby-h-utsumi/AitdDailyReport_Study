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
    public class EmployeeCodeOptionsController : ControllerBase
    {
        private readonly DailyReportDbContext _context;

        public EmployeeCodeOptionsController(DailyReportDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmployeeCodeOption>>> GetEmployeeCodeOptions()
        {
            try
            {
                var options = await _context.EmployeeCodeOptions
                    .Select(x => new EmployeeCodeOption
                    {
                        Id = x.Id,
                        EmployeeCode = x.EmployeeCode,
                        Name = x.Name
                    })
                    .ToListAsync();
                return options;
            }
            catch
            {
                // データベース接続エラー時はダミーデータを返す
                var dummyOptions = new List<EmployeeCodeOption>
                {
                    new EmployeeCodeOption { Id = 1, EmployeeCode = 1001, Name = "田中太郎" },
                    new EmployeeCodeOption { Id = 2, EmployeeCode = 1002, Name = "佐藤花子" },
                    new EmployeeCodeOption { Id = 3, EmployeeCode = 1003, Name = "鈴木一郎" }
                };
                return await Task.FromResult(dummyOptions);
            }
        }
    }
}
