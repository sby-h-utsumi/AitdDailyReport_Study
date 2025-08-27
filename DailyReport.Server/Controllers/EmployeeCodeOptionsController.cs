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
    }
}
