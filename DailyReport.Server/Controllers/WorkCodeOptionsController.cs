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
    }
}
