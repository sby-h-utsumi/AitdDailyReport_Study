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
    public class ProductCodeOptionsController : ControllerBase
    {
        private readonly DailyReportDbContext _context;

        public ProductCodeOptionsController(DailyReportDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductCodeOption>>> GetProductCodeOptions()
        {
            var options = await _context.ProductCodeOptions
                .Select(x => new ProductCodeOption
                {
                    Id = x.Id,
                    ProductCode = x.ProductCode,
                    Name = x.Name
                })
                .ToListAsync();
            return options;
        }
    }
}
